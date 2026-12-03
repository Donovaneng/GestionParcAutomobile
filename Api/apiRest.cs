using System.Text.Json.Serialization;
using ParcAuto;

namespace ParcAuto.Api;

// Corps des requêtes JSON
public record LocationDemande(int IdClient, int IdVehicule, DateTime DateDebut, DateTime DateFinPrevue);
public record RetourDemande(DateTime? DateRetour);

public static class ApiRest
{
    // Démarre l'API REST avec les services déjà construits par l'application console.
    public static Task Demarrer(
        IVehiculeService vehicules,
        IClientService clients,
        ILocationService locations,
        string url = "http://localhost:5000")
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls(url);
        builder.Logging.ClearProviders(); // évite de polluer le menu console (retirer pour déboguer)

        // Les services sont enregistrés tels quels : même instances (donc mêmes listes) que la console
        builder.Services.AddSingleton(vehicules);
        builder.Services.AddSingleton(clients);
        builder.Services.AddSingleton(locations);

        // Les statuts s'affichent en texte ("Disponible") et non en nombre
        builder.Services.ConfigureHttpJsonOptions(o =>
            o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        var app = builder.Build();

        // Transforme les exceptions métier en codes HTTP
        app.Use(async (ctx, next) =>
        {
            try
            {
                await next();
            }
            catch (Exception ex)
            {
                var (code, message) = ex switch
                {
                    VehiculeIntrouvableException or ClientIntrouvableException or LocationIntrouvableException
                        => (StatusCodes.Status404NotFound, ex.Message),
                    VehiculeIndisponibleException or ImmatriculationDejaExistanteException
                        => (StatusCodes.Status409Conflict, ex.Message),
                    DatesInvalidesException
                        => (StatusCodes.Status400BadRequest, ex.Message),
                    _ => (StatusCodes.Status500InternalServerError, "Erreur interne du serveur.")
                };
                ctx.Response.StatusCode = code;
                await ctx.Response.WriteAsJsonAsync(new { erreur = message });
            }
        });

        app.MapGet("/", () => "API Location de véhicules : en ligne");

        // ----- Véhicules -----
        var v = app.MapGroup("/vehicules");
        v.MapGet("/", (IVehiculeService s) => Results.Ok(s.GetAll()));
        v.MapGet("/disponibles", (IVehiculeService s) => Results.Ok(s.GetDisponibles()));
        v.MapGet("/recherche", (IVehiculeService s, string? marque, string? modele, Statut? statut, decimal? prixMax) =>
            Results.Ok(s.Rechercher(marque, modele, statut, prixMax)));
        v.MapGet("/{id:int}", (int id, IVehiculeService s) => Results.Ok(s.GetById(id)));
        v.MapPost("/", (Vehicule vehicule, IVehiculeService s) =>
        {
            var cree = s.Add(vehicule);
            return Results.Created($"/vehicules/{cree.Id}", cree);
        });
        v.MapPut("/{id:int}", (int id, Vehicule vehicule, IVehiculeService s) =>
            Results.Ok(s.Update(id, vehicule)));
        v.MapDelete("/{id:int}", (int id, IVehiculeService s) =>
        {
            s.Delete(id);
            return Results.NoContent();
        });

        // ----- Clients -----
        var c = app.MapGroup("/clients");
        c.MapGet("/", (IClientService s) => Results.Ok(s.GetAll()));
        c.MapGet("/{id:int}", (int id, IClientService s) => Results.Ok(s.GetById(id)));
        c.MapGet("/{id:int}/locations", (int id, IClientService cs, ILocationService ls) =>
        {
            cs.GetById(id); // 404 si le client n'existe pas
            return Results.Ok(ls.GetByClient(id));
        });
        c.MapPost("/", (Client client, IClientService s) =>
        {
            var cree = s.Add(client);
            return Results.Created($"/clients/{cree.Id}", cree);
        });
        c.MapPut("/{id:int}", (int id, Client client, IClientService s) =>
            Results.Ok(s.Update(id, client)));
        c.MapDelete("/{id:int}", (int id, IClientService s) =>
        {
            s.Delete(id);
            return Results.NoContent();
        });

        // ----- Locations -----
        var l = app.MapGroup("/locations");
        l.MapGet("/", (ILocationService s) => Results.Ok(s.GetAll()));
        l.MapPost("/", (LocationDemande d, ILocationService s) =>
        {
            var loc = s.Louer(d.IdClient, d.IdVehicule, d.DateDebut, d.DateFinPrevue);
            return Results.Created($"/locations/{loc.Id}", loc);
        });
        l.MapPut("/{id:int}/retour", (int id, RetourDemande? demande, ILocationService s) =>
            Results.Ok(s.Retourner(id, demande?.DateRetour ?? DateTime.Now)));

        return app.RunAsync();
    }
}
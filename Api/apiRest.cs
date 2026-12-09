using System.Text.Json.Serialization;
using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;
using GestionParcAutomobile.Services;
using GestionParcAutomobile.Exceptions;

namespace GestionParcAutomobile.Api;

// Corps des requêtes JSON
public record LocationDemande(int IdClient, int IdVehicule, DateTime DateDebut, DateTime DateFinPrevue);
public record RetourDemande(DateTime? DateRetour);
public record MaintenanceDemande(string Type, decimal Cout);

public static class ApiRest
{
    // Démarre l'API REST avec les services déjà construits par l'application console.
    public static Task Demarrer(
        IVehiculeService vehicules,
        IClientService clients,
        ILocationService locations,
        IMaintenanceService maintenances,
        IMaintenanceRepository maintenanceRepo,   // sert uniquement à LIRE la liste des maintenances
        string url = "http://localhost:5000")
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls(url);
        builder.Logging.ClearProviders(); // évite de polluer le menu console (retirer pour déboguer)

        // Les statuts s'affichent en texte ("Disponible", "EnMaintenance")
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
                    VehiculeIndisponibleException or ImmatriculationDejaExistanteException or InvalidOperationException
                        => (StatusCodes.Status409Conflict, ex.Message),
                    DatesInvalidesException
                        => (StatusCodes.Status400BadRequest, ex.Message),
                    _ => (StatusCodes.Status500InternalServerError, "Erreur interne du serveur.")
                };
                ctx.Response.StatusCode = code;
                await ctx.Response.WriteAsJsonAsync(new { erreur = message });
            }
        });

        app.MapGet("/", () => "API Gestion du parc automobile : en ligne");

        // ----- Véhicules -----
        var grpV = app.MapGroup("/vehicules");
        grpV.MapGet("/", () => Results.Ok(vehicules.GetAll()));
        grpV.MapGet("/disponibles", () => Results.Ok(vehicules.GetDisponibles()));
        grpV.MapGet("/recherche", (string? marque, string? modele, StatutVehicule? statut, decimal? prixMax) =>
            Results.Ok(vehicules.Rechercher(marque, modele, statut, prixMax)));
        grpV.MapGet("/{id:int}", (int id) => Results.Ok(vehicules.GetById(id)));
        grpV.MapPost("/", (Vehicule vehicule) =>
        {
            vehicules.Ajouter(vehicule);
            return Results.Created($"/vehicules/{vehicule.Id}", vehicule);
        });
        grpV.MapPut("/{id:int}", (int id, Vehicule vehicule) =>
        {
            vehicules.GetById(id);          // 404 si le véhicule n'existe pas
            vehicule.Id = id;
            vehicules.Modifier(vehicule);
            return Results.Ok(vehicules.GetById(id));
        });
        grpV.MapDelete("/{id:int}", (int id) =>
        {
            vehicules.Supprimer(id);
            return Results.NoContent();
        });

        // Historique des locations d'un véhicule
        grpV.MapGet("/{id:int}/locations", (int id) =>
        {
            vehicules.GetById(id);
            return Results.Ok(locations.GetHistoriqueByVehicule(id));
        });

        // Maintenance : enregistrer (le véhicule passe à l'état EnMaintenance) et consulter
        grpV.MapPost("/{id:int}/maintenances", (int id, MaintenanceDemande demande) =>
        {
            maintenances.EnregistrerMaintenance(id, demande.Type, demande.Cout);
            var statut = vehicules.GetById(id).Statut;
            return Results.Created($"/vehicules/{id}/maintenances",
                new { idVehicule = id, demande.Type, demande.Cout, statutVehicule = statut });
        });
        grpV.MapGet("/{id:int}/maintenances", (int id) =>
        {
            vehicules.GetById(id);
            return Results.Ok(maintenanceRepo.GetByVehicule(id));
        });

        // Toutes les maintenances
        app.MapGet("/maintenances", () => Results.Ok(maintenanceRepo.GetAll()));

        // ----- Clients -----
        var grpC = app.MapGroup("/clients");
        grpC.MapGet("/", () => Results.Ok(clients.GetAll()));
        grpC.MapGet("/recherche", (string nom) => Results.Ok(clients.RechercherParNom(nom)));
        grpC.MapGet("/{id:int}", (int id) => Results.Ok(clients.GetById(id)));
        grpC.MapGet("/{id:int}/locations", (int id) =>
        {
            clients.GetById(id);            // 404 si le client n'existe pas
            return Results.Ok(locations.GetHistoriqueByClient(id));
        });
        grpC.MapPost("/", (Client client) =>
        {
            clients.Ajouter(client);
            return Results.Created($"/clients/{client.Id}", client);
        });
        grpC.MapPut("/{id:int}", (int id, Client client) =>
        {
            clients.GetById(id);
            client.Id = id;
            clients.Modifier(client);
            return Results.Ok(clients.GetById(id));
        });
        grpC.MapDelete("/{id:int}", (int id) =>
        {
            clients.Supprimer(id);
            return Results.NoContent();
        });

        // ----- Locations -----
        var grpL = app.MapGroup("/locations");
        grpL.MapPost("/", (LocationDemande demande) =>
        {
            var loc = locations.Louer(demande.IdClient, demande.IdVehicule, demande.DateDebut, demande.DateFinPrevue);
            return Results.Created($"/locations/{loc.Id}", loc);
        });
        grpL.MapPut("/{id:int}/retour", (int id, RetourDemande? demande) =>
            Results.Ok(locations.Retourner(id, demande?.DateRetour ?? DateTime.Now)));
        grpL.MapGet("/en-cours", () => Results.Ok(locations.GetEnCours()));
        grpL.MapGet("/statistiques", () => Results.Ok(new
        {
            chiffreAffairesTotal = locations.GetChiffreAffairesTotal(),
            nombreLocationsEnCours = locations.GetEnCours().Count()
        }));

        return app.RunAsync();
    }
}
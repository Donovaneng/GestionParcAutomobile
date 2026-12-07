using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;

namespace GestionParcAutomobile.Services;

// Petits objets servant à transporter les résultats des statistiques vers les vues / l'API.
public record StatVehicule(int IdVehicule, string Immatriculation, string Libelle,
                           int NombreLocations, int JoursLoues, decimal ChiffreAffaires);

public record StatClient(int IdClient, string NomComplet, int NombreLocations, decimal MontantDepense);

public record RevenuMensuel(int Annee, int Mois, int NombreLocations, decimal ChiffreAffaires);

public record CoutMaintenanceVehicule(int IdVehicule, string Libelle, int NombreMaintenances, decimal CoutTotal);

public record BilanVehicule(int IdVehicule, string Libelle, decimal Revenus, decimal CoutsMaintenance, decimal Benefice);

/// <summary>
/// Statistiques et rapports du parc, calculés avec des expressions lambda (LINQ).
/// Ce service ne modifie aucune donnée : il lit seulement les repositories.
/// </summary>
public class StatistiquesService : IStatistiquesService
{
    private readonly IVehiculeRepository _vehicules;
    private readonly IClientRepository _clients;
    private readonly ILocationRepository _locations;
    private readonly IMaintenanceRepository _maintenances;

    public StatistiquesService(
        IVehiculeRepository vehicules,
        IClientRepository clients,
        ILocationRepository locations,
        IMaintenanceRepository maintenances)
    {
        _vehicules = vehicules;
        _clients = clients;
        _locations = locations;
        _maintenances = maintenances;
    }

    // Nombre de jours facturables d'une location (minimum 1 jour).
    // Si le véhicule n'est pas encore rendu, on compte jusqu'à maintenant.
    private static int DureeEnJours(Location l)
    {
        DateTime fin = l.DateRetour ?? DateTime.Now;
        return Math.Max(1, (int)Math.Ceiling((fin - l.DateDebut).TotalDays));
    }

    private static string Libelle(Vehicule v) => $"{v.Marque} {v.Modele}";

    // ===================== VÉHICULES =====================

    // Pour chaque véhicule : nombre de locations, jours loués et chiffre d'affaires.
    // GroupJoin = "pour chaque véhicule, rattache la liste de ses locations".
    public List<StatVehicule> ChiffreAffairesParVehicule()
        => _vehicules.GetAll()
            .GroupJoin(
                _locations.GetAll(),
                v => v.Id,                    // clé côté véhicule
                l => l.IdVehicule,            // clé côté location
                (v, locs) =>
                {
                    var liste = locs.ToList();
                    return new StatVehicule(
                        v.Id,
                        v.Immatriculation,
                        Libelle(v),
                        liste.Count,
                        liste.Sum(l => DureeEnJours(l)),
                        liste.Sum(l => l.MontantTotal));
                })
            .OrderByDescending(s => s.ChiffreAffaires)
            .ToList();

    // Les véhicules les plus demandés (par nombre de locations).
    public List<StatVehicule> VehiculesLesPlusLoues(int top = 5)
        => ChiffreAffairesParVehicule()
            .Where(s => s.NombreLocations > 0)
            .OrderByDescending(s => s.NombreLocations)
            .ThenByDescending(s => s.ChiffreAffaires)
            .Take(top)
            .ToList();

    // Véhicules qui n'ont jamais été loués.
    public List<Vehicule> VehiculesSansLocation()
    {
        var idsLoues = _locations.GetAll().Select(l => l.IdVehicule).ToHashSet();
        return _vehicules.GetAll()
            .Where(v => !idsLoues.Contains(v.Id))
            .ToList();
    }

    // Véhicules à surveiller : kilométrage au-dessus d'un seuil.
    public List<Vehicule> VehiculesKilometrageEleve(int seuilKm)
        => _vehicules.GetAll()
            .Where(v => v.Kilometrage >= seuilKm)
            .OrderByDescending(v => v.Kilometrage)
            .ToList();

    // Combien de véhicules par statut (Disponible, Loue, EnMaintenance).
    public Dictionary<StatutVehicule, int> RepartitionParStatut()
    {
        var comptage = _vehicules.GetAll()
            .GroupBy(v => v.Statut)
            .ToDictionary(g => g.Key, g => g.Count());

        // On s'assure que tous les statuts apparaissent, même avec 0 véhicule
        foreach (var statut in Enum.GetValues<StatutVehicule>())
            comptage.TryAdd(statut, 0);

        return comptage;
    }

    // Pourcentage du parc actuellement loué.
    public double TauxOccupation()
    {
        var tous = _vehicules.GetAll();
        if (tous.Count == 0) return 0;
        return tous.Count(v => v.Statut == StatutVehicule.Loue) * 100.0 / tous.Count;
    }

    public decimal PrixMoyenParJour()
    {
        var tous = _vehicules.GetAll();
        return tous.Any() ? tous.Average(v => v.PrixParJour) : 0m;
    }

    // ===================== CLIENTS =====================

    // Les clients qui ont le plus dépensé.
    public List<StatClient> MeilleursClients(int top = 5)
        => _locations.GetAll()
            .GroupBy(l => l.IdClient)
            .Select(g =>
            {
                var client = _clients.GetById(g.Key);
                string nom = client is null ? "Client supprimé" : $"{client.Prenom} {client.Nom}";
                return new StatClient(g.Key, nom, g.Count(), g.Sum(l => l.MontantTotal));
            })
            .OrderByDescending(s => s.MontantDepense)
            .Take(top)
            .ToList();

    // ===================== LOCATIONS =====================

    // Locations non rendues dont la date de fin prévue est dépassée.
    public List<Location> LocationsEnRetard(DateTime? maintenant = null)
    {
        DateTime ref_ = maintenant ?? DateTime.Now;
        return _locations.GetEnCours()
            .Where(l => l.DateFinPrevue < ref_)
            .OrderBy(l => l.DateFinPrevue)
            .ToList();
    }

    // Durée moyenne (en jours) des locations terminées.
    public double DureeMoyenneLocation()
    {
        var terminees = _locations.GetAll().Where(l => l.DateRetour != null).ToList();
        return terminees.Any() ? terminees.Average(l => DureeEnJours(l)) : 0;
    }

    // Chiffre d'affaires mois par mois pour une année donnée.
    public List<RevenuMensuel> RevenusParMois(int annee)
        => _locations.GetAll()
            .Where(l => l.DateDebut.Year == annee)
            .GroupBy(l => l.DateDebut.Month)
            .Select(g => new RevenuMensuel(annee, g.Key, g.Count(), g.Sum(l => l.MontantTotal)))
            .OrderBy(r => r.Mois)
            .ToList();

    // ===================== MAINTENANCE =====================

    public decimal CoutMaintenanceTotal()
        => _maintenances.GetAll().Sum(m => m.Cout);

    public List<CoutMaintenanceVehicule> CoutMaintenanceParVehicule()
        => _vehicules.GetAll()
            .GroupJoin(
                _maintenances.GetAll(),
                v => v.Id,
                m => m.IdVehicule,
                (v, ms) =>
                {
                    var liste = ms.ToList();
                    return new CoutMaintenanceVehicule(v.Id, Libelle(v), liste.Count, liste.Sum(m => m.Cout));
                })
            .Where(c => c.NombreMaintenances > 0)
            .OrderByDescending(c => c.CoutTotal)
            .ToList();

    // ===================== RENTABILITÉ =====================

    // Bénéfice par véhicule = revenus des locations - coûts de maintenance.
    public List<BilanVehicule> BilanParVehicule()
    {
        var revenus = _locations.GetAll()
            .GroupBy(l => l.IdVehicule)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.MontantTotal));

        var couts = _maintenances.GetAll()
            .GroupBy(m => m.IdVehicule)
            .ToDictionary(g => g.Key, g => g.Sum(m => m.Cout));

        return _vehicules.GetAll()
            .Select(v =>
            {
                decimal r = revenus.GetValueOrDefault(v.Id);
                decimal c = couts.GetValueOrDefault(v.Id);
                return new BilanVehicule(v.Id, Libelle(v), r, c, r - c);
            })
            .OrderByDescending(b => b.Benefice)
            .ToList();
    }
}
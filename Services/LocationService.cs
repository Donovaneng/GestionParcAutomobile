using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;
using GestionParcAutomobile.Exceptions;

namespace GestionParcAutomobile.Services;

public class LocationService : ILocationService
{
    private readonly ILocationRepository _locationRepo;
    private readonly IVehiculeRepository _vehiculeRepo;
    private readonly IClientRepository _clientRepo;

    public LocationService(
        ILocationRepository locationRepo,
        IVehiculeRepository vehiculeRepo,
        IClientRepository clientRepo)
    {
        _locationRepo = locationRepo;
        _vehiculeRepo = vehiculeRepo;
        _clientRepo = clientRepo;
    }

    public Location Louer(int idClient, int idVehicule, DateTime dateDebut, DateTime dateFinPrevue)
    {
        // Vérifications métier
        var client = _clientRepo.GetById(idClient);
        if (client == null) throw new ClientIntrouvableException($"Client #{idClient} introuvable.");

        var vehicule = _vehiculeRepo.GetById(idVehicule);
        if (vehicule == null) throw new VehiculeIntrouvableException($"Véhicule #{idVehicule} introuvable.");

        if (vehicule.Statut != StatutVehicule.Disponible)
            throw new VehiculeIndisponibleException($"Véhicule #{idVehicule} n'est pas disponible (statut: {vehicule.Statut}).");

        if (dateFinPrevue < dateDebut)
            throw new DatesInvalidesException("La date de fin prévue doit être postérieure à la date de début.");

        // Calcul montant
        int nbJours = Math.Max(1, (int)Math.Ceiling((dateFinPrevue - dateDebut).TotalDays));
        decimal montant = nbJours * vehicule.PrixParJour;

        // Créer location
        var location = new Location
        {
            IdClient = idClient,
            IdVehicule = idVehicule,
            DateDebut = dateDebut,
            DateFinPrevue = dateFinPrevue,
            MontantTotal = montant
        };

        _locationRepo.Ajouter(location);

        // Mettre à jour statut véhicule
        vehicule.Statut = StatutVehicule.Loue;
        _vehiculeRepo.Modifier(vehicule);

        return location;
    }

    public Location Retourner(int idLocation, DateTime dateRetour)
    {
        var location = _locationRepo.GetById(idLocation);
        if (location == null) throw new LocationIntrouvableException($"Location #{idLocation} introuvable.");
        if (location.DateRetour != null) throw new InvalidOperationException("Cette location est déjà terminée.");

        if (dateRetour < location.DateDebut)
            throw new DatesInvalidesException("La date de retour ne peut pas être antérieure à la date de début.");

        // Recalculer montant réel
        int nbJoursReels = Math.Max(1, (int)Math.Ceiling((dateRetour - location.DateDebut).TotalDays));
        var vehicule = _vehiculeRepo.GetById(location.IdVehicule);
        if (vehicule != null)
        {
            location.MontantTotal = nbJoursReels * vehicule.PrixParJour;
        }

        location.DateRetour = dateRetour;
        _locationRepo.Modifier(location);

        // Remettre véhicule dispo
        if (vehicule != null)
        {
            vehicule.Statut = StatutVehicule.Disponible;
            _vehiculeRepo.Modifier(vehicule);
        }

        return location;
    }

    public List<Location> GetEnCours() => _locationRepo.GetEnCours();

    public List<Location> GetHistoriqueByClient(int idClient) => _locationRepo.GetByClient(idClient);

    public List<Location> GetHistoriqueByVehicule(int idVehicule) => _locationRepo.GetByVehicule(idVehicule);

    public decimal GetChiffreAffairesTotal() => _locationRepo.GetAll().Sum(l => l.MontantTotal);
}
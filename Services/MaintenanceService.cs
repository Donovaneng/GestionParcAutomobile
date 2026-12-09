
using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;
using GestionParcAutomobile.Exceptions;

namespace GestionParcAutomobile.Services;

public class MaintenanceService : IMaintenanceService
{
    private readonly IMaintenanceRepository _maintenanceRepository;
    private readonly IVehiculeRepository _vehiculeRepository;
    // Permet de vérifier les réservations du véhicule avant une maintenance.
    private readonly ILocationRepository _locationRepository;
    // Initialise les repositories nécessaires à la gestion des maintenances.
    public MaintenanceService(
        IMaintenanceRepository maintenanceRepository,
        IVehiculeRepository vehiculeRepository,
        ILocationRepository locationRepository)
    {
        // Ces repositories fournissent l'historique et l'état métier des dépendances.
        _maintenanceRepository = maintenanceRepository
            ?? throw new ArgumentNullException(nameof(maintenanceRepository));
        _vehiculeRepository = vehiculeRepository
            ?? throw new ArgumentNullException(nameof(vehiculeRepository));
        _locationRepository = locationRepository
            ?? throw new ArgumentNullException(nameof(locationRepository));
    }

    public List<Maintenance> GetAll() => _maintenanceRepository.GetAll();

    public List<Maintenance> GetByVehicule(int idVehicule)
    {
        _ = _vehiculeRepository.GetById(idVehicule)
            ?? throw new VehiculeIntrouvableException(idVehicule);

        return _maintenanceRepository.GetByVehicule(idVehicule);
    }

    public List<Maintenance> GetEnCours() => _maintenanceRepository.GetEnCours();

    public List<Maintenance> GetTerminees() => _maintenanceRepository.GetTerminees();

    // Enregistre une maintenance uniquement pour un véhicule disponible.
    public void EnregistrerMaintenance(int idVehicule, string type, decimal cout)
    {
        // Vérifie que le véhicule existe.
        Vehicule vehicule = _vehiculeRepository.GetById(idVehicule)
            ?? throw new VehiculeIntrouvableException(idVehicule);

        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException(
                "Le type de maintenance est obligatoire.",
                nameof(type));

        type = type.Trim();

        // Seuls les véhicules disponibles peuvent entrer en maintenance.
        if (vehicule.Statut != StatutVehicule.Disponible)
            throw new InvalidOperationException(
                "Seuls les véhicules disponibles peuvent entrer en maintenance.");

        // Toute location non retournée représente une occupation ou une réservation.
        bool locationOuverte = _locationRepository
            .GetByVehicule(idVehicule)
            .Any(location => location.DateRetour is null);

        if (locationOuverte)
            throw new InvalidOperationException(
                "Impossible de mettre ce véhicule en maintenance : une location ou réservation est en cours.");

        if (_maintenanceRepository.GetEnCours()
            .Any(maintenance => maintenance.IdVehicule == idVehicule))
        {
            throw new InvalidOperationException(
                "Ce véhicule possède déjà une maintenance en cours.");
        }

        // Vérifie que le coût n'est pas négatif.
        if (cout < 0)
            throw new ArgumentOutOfRangeException(
                nameof(cout),
                "Le coût de maintenance ne peut pas être négatif.");

        // Crée et enregistre la maintenance.
        Maintenance maintenance = new()
        {
            IdVehicule = idVehicule,
            Type = type,
            Date = DateTime.Now,
            Cout = cout
        };

        _maintenanceRepository.Ajouter(maintenance);

        // Met à jour le statut du véhicule.
        vehicule.Statut = StatutVehicule.EnMaintenance;
        if (!_vehiculeRepository.Modifier(vehicule))
            throw new VehiculeIntrouvableException(idVehicule);
    }

    // Termine la maintenance et remet le véhicule à l'état disponible.
    public Maintenance TerminerMaintenance(int idVehicule)
    {
        // Vérifie que le véhicule existe.
        Vehicule vehicule = _vehiculeRepository.GetById(idVehicule)
            ?? throw new VehiculeIntrouvableException(idVehicule);

        List<Maintenance> maintenancesActives = _maintenanceRepository
            .GetByVehicule(idVehicule)
            .Where(maintenance => maintenance.DateFin is null)
            .ToList();

        // Exige un enregistrement actif unique pour empêcher les clôtures fantômes ou répétées.
        if (vehicule.Statut != StatutVehicule.EnMaintenance ||
            maintenancesActives.Count != 1)
        {
            throw new InvalidOperationException(
                "Ce véhicule ne possède pas exactement une maintenance en cours.");
        }

        Maintenance maintenance = maintenancesActives[0];
        DateTime dateFin = DateTime.Now;
        if (dateFin < maintenance.Date)
            throw new InvalidOperationException(
                "La date de fin ne peut pas précéder le début de la maintenance.");

        maintenance.DateFin = dateFin;
        if (!_maintenanceRepository.Modifier(maintenance))
            throw new InvalidOperationException(
                "La maintenance n'a pas pu être clôturée.");

        // Une location commencée et non retournée reste prioritaire sur le statut disponible.
        bool locationCommencee = _locationRepository
            .GetByVehicule(idVehicule)
            .Any(location =>
                location.DateRetour is null &&
                location.DateDebut.Date <= DateTime.Today);

        vehicule.Statut = locationCommencee
            ? StatutVehicule.Loue
            : StatutVehicule.Disponible;

        if (!_vehiculeRepository.Modifier(vehicule))
            throw new VehiculeIntrouvableException(idVehicule);

        return maintenance;
    }
}

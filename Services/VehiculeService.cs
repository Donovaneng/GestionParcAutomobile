using GestionParcAutomobile.Exceptions;
using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;

namespace GestionParcAutomobile.Services;

public class VehiculeService : IVehiculeService
{
    // Repositories nécessaires aux véhicules et à leurs historiques métier.
    private readonly IVehiculeRepository _vehiculeRepository;
    private readonly ILocationRepository _locationRepository;
    private readonly IMaintenanceRepository _maintenanceRepository;

    // Ces repositories servent à contrôler le statut et à préserver les historiques liés.
    public VehiculeService(
        IVehiculeRepository vehiculeRepository,
        ILocationRepository locationRepository,
        IMaintenanceRepository maintenanceRepository)
    {
        _vehiculeRepository = vehiculeRepository
            ?? throw new ArgumentNullException(nameof(vehiculeRepository));
        _locationRepository = locationRepository
            ?? throw new ArgumentNullException(nameof(locationRepository));
        _maintenanceRepository = maintenanceRepository
            ?? throw new ArgumentNullException(nameof(maintenanceRepository));
    }

    // Ajoute un véhicule après vérification de son immatriculation.
    public void Ajouter(Vehicule vehicule)
    {
        ArgumentNullException.ThrowIfNull(vehicule);
        ValiderEtNormaliser(vehicule);

        if (_vehiculeRepository.GetByImmatriculation(vehicule.Immatriculation) is not null)
            throw new ImmatriculationDejaExistanteException(vehicule.Immatriculation);

        if (vehicule.Statut != StatutVehicule.Disponible)
            throw new InvalidOperationException(
                "Un nouveau véhicule doit être disponible ; utilisez les services de location ou de maintenance pour changer son statut.");

        _vehiculeRepository.Ajouter(vehicule);
    }

    public List<Vehicule> GetAll()
    {
        // Réconcilie les réservations arrivées et les maintenances encore actives.
        return _vehiculeRepository.GetAll()
            .Select(SynchroniserStatut)
            .ToList();
    }

    // Recherche un véhicule ou déclenche une exception s'il est introuvable.
    public Vehicule GetById(int id)
    {
        Vehicule vehicule = _vehiculeRepository.GetById(id)
            ?? throw new VehiculeIntrouvableException(id);
        return SynchroniserStatut(vehicule);
    }

    public List<Vehicule> GetDisponibles()
    {
        return GetAll()
            .Where(vehicule => vehicule.Statut == StatutVehicule.Disponible)
            .ToList();
    }

    public List<Vehicule> Rechercher(
        string? marque,
        string? modele,
        StatutVehicule? statut,
        decimal? prixMax)
    {
        _ = GetAll();
        return _vehiculeRepository.Rechercher(marque, modele, statut, prixMax);
    }

    public void Modifier(Vehicule vehicule)
    {
        ArgumentNullException.ThrowIfNull(vehicule);
        ValiderEtNormaliser(vehicule);

        _ = GetById(vehicule.Id);

        // Vérifie qu'aucun autre véhicule ne possède cette immatriculation.
        Vehicule? existant = _vehiculeRepository.GetByImmatriculation(vehicule.Immatriculation);

        if (existant is not null && existant.Id != vehicule.Id)
            throw new ImmatriculationDejaExistanteException(vehicule.Immatriculation);

        StatutVehicule statutAttendu = CalculerStatutAttendu(vehicule.Id);
        if (vehicule.Statut != statutAttendu)
            throw new InvalidOperationException(
                $"Le statut du véhicule doit être « {statutAttendu} » selon ses locations et maintenances.");

        if (!_vehiculeRepository.Modifier(vehicule))
            throw new VehiculeIntrouvableException(vehicule.Id);
    }

    // Préserve les références des historiques de locations et de maintenances.
    public void Supprimer(int id)
    {
        Vehicule vehicule = GetById(id);

        if (_locationRepository.GetByVehicule(id).Count > 0 ||
            _maintenanceRepository.GetByVehicule(id).Count > 0)
        {
            throw new InvalidOperationException(
                "Impossible de supprimer un véhicule possédant un historique de locations ou de maintenances.");
        }

        if (vehicule.Statut == StatutVehicule.Loue ||
            vehicule.Statut == StatutVehicule.EnMaintenance)
        {
            throw new InvalidOperationException(
                "Impossible de supprimer un véhicule loué ou en maintenance.");
        }

        if (!_vehiculeRepository.Supprimer(id))
            throw new VehiculeIntrouvableException(id);
    }

    private StatutVehicule CalculerStatutAttendu(int idVehicule)
    {
        bool maintenanceEnCours = _maintenanceRepository
            .GetByVehicule(idVehicule)
            .Any(maintenance => maintenance.DateFin is null);

        bool locationEnCours = _locationRepository
            .GetByVehicule(idVehicule)
            .Any(location =>
                location.DateRetour is null &&
                location.DateDebut.Date <= DateTime.Today);

        if (maintenanceEnCours && locationEnCours)
            throw new InvalidOperationException(
                "Le véhicule ne peut pas être simultanément en location et en maintenance.");

        if (maintenanceEnCours)
            return StatutVehicule.EnMaintenance;

        return locationEnCours
            ? StatutVehicule.Loue
            : StatutVehicule.Disponible;
    }

    private Vehicule SynchroniserStatut(Vehicule vehicule)
    {
        StatutVehicule statutAttendu = CalculerStatutAttendu(vehicule.Id);
        if (vehicule.Statut == statutAttendu)
            return vehicule;

        vehicule.Statut = statutAttendu;
        if (!_vehiculeRepository.Modifier(vehicule))
            throw new VehiculeIntrouvableException(vehicule.Id);

        return vehicule;
    }

    private static void ValiderEtNormaliser(Vehicule vehicule)
    {
        if (string.IsNullOrWhiteSpace(vehicule.Immatriculation))
            throw new ArgumentException(
                "L'immatriculation est obligatoire.",
                nameof(vehicule));
        if (string.IsNullOrWhiteSpace(vehicule.Marque))
            throw new ArgumentException("La marque est obligatoire.", nameof(vehicule));
        if (string.IsNullOrWhiteSpace(vehicule.Modele))
            throw new ArgumentException("Le modèle est obligatoire.", nameof(vehicule));
        if (vehicule.Annee <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(vehicule),
                "L'année du véhicule doit être positive.");
        if (vehicule.Kilometrage < 0)
            throw new ArgumentOutOfRangeException(
                nameof(vehicule),
                "Le kilométrage ne peut pas être négatif.");
        if (vehicule.PrixParJour < 0)
            throw new ArgumentOutOfRangeException(
                nameof(vehicule),
                "Le tarif journalier ne peut pas être négatif.");
        if (!Enum.IsDefined(vehicule.Statut))
            throw new ArgumentOutOfRangeException(
                nameof(vehicule),
                "Le statut du véhicule est invalide.");

        vehicule.Immatriculation = vehicule.Immatriculation.Trim();
        vehicule.Marque = vehicule.Marque.Trim();
        vehicule.Modele = vehicule.Modele.Trim();
    }
}

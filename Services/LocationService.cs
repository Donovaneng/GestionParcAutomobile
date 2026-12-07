
using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;
using GestionParcAutomobile.Exceptions;

namespace GestionParcAutomobile.Services;

public class LocationService : ILocationService
{
    // Dépendances nécessaires à la gestion des locations.
    private readonly ILocationRepository _locationRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IVehiculeRepository _vehiculeRepository;

    // Initialise le service avec les repositories nécessaires.
    public LocationService(
        ILocationRepository locationRepository,
        IClientRepository clientRepository,
        IVehiculeRepository vehiculeRepository)
    {
        // Les repositories fournissent les locations et les entités associées.
        _locationRepository = locationRepository
            ?? throw new ArgumentNullException(nameof(locationRepository));
        _clientRepository = clientRepository
            ?? throw new ArgumentNullException(nameof(clientRepository));
        _vehiculeRepository = vehiculeRepository
            ?? throw new ArgumentNullException(nameof(vehiculeRepository));
    }

    // Enregistre une location après vérification des disponibilités.
    public Location Louer(
        int idClient,
        int idVehicule,
        DateTime dateDebut,
        DateTime dateFinPrevue)
    {
        // Vérifie l'existence du client et du véhicule.
        _ = _clientRepository.GetById(idClient)
            ?? throw new ClientIntrouvableException(idClient);

        Vehicule vehicule = _vehiculeRepository.GetById(idVehicule)
            ?? throw new VehiculeIntrouvableException(idVehicule);

        // Un véhicule en maintenance ne peut pas être loué.
        if (vehicule.Statut == StatutVehicule.EnMaintenance)
            throw new VehiculeIndisponibleException(
                "Ce véhicule est actuellement en maintenance.");

        // Vérifie la cohérence des dates.
        if (dateFinPrevue.Date < dateDebut.Date)
            throw new DatesInvalidesException(
                "La date de fin doit être postérieure ou égale à la date de début.");

        // Vérifie qu'aucune location existante ne chevauche la période demandée.
        List<Location> historique =
            _locationRepository.GetByVehicule(idVehicule);

        foreach (Location locationExistante in historique)
        {
             // Bloque toute nouvelle location si un véhicule est en retard de retour.
            if (locationExistante.DateRetour == null &&
                locationExistante.DateFinPrevue.Date < DateTime.Today)
            {
                throw new VehiculeIndisponibleException(
                    "Ce véhicule est toujours en location et sa date de retour est dépassée.");
            }

            DateTime finOccupee = locationExistante.DateFinPrevue.Date;

            if (locationExistante.DateRetour.HasValue &&
                locationExistante.DateRetour.Value.Date > finOccupee)
            {
                finOccupee = locationExistante.DateRetour.Value.Date;
            }

            bool chevauchement =
                dateDebut.Date <= finOccupee &&
                dateFinPrevue.Date >= locationExistante.DateDebut.Date;

            if (chevauchement)
                throw new VehiculeIndisponibleException(
                    "Ce véhicule est déjà réservé pendant cette période.");

        }


        // Calcule le montant prévu, en comptant le jour de départ.
        int nombreJours =
            (dateFinPrevue.Date - dateDebut.Date).Days + 1;

        Location nouvelleLocation = new()
        {
            IdClient = idClient,
            IdVehicule = idVehicule,
            DateDebut = dateDebut,
            DateFinPrevue = dateFinPrevue,
            TarifJournalier = vehicule.PrixParJour,
            MontantTotal = nombreJours * vehicule.PrixParJour
        };

        _locationRepository.Ajouter(nouvelleLocation);

        // Le véhicule devient loué uniquement si la location a déjà commencé.
        // Synchronise le statut selon les locations réellement commencées.
        MettreAJourStatutVehicule(vehicule);
         return nouvelleLocation;
    }
    // Enregistre le retour du véhicule et calcule le montant définitif.
    public ResultatRetourLocation Retourner(int idLocation, DateTime dateRetour)
    {
        // Recherche la location concernée.
        Location location = _locationRepository.GetById(idLocation)
            ?? throw new LocationIntrouvableException(idLocation);

        // Empêche de clôturer une location déjà retournée.
        if (location.DateRetour.HasValue)
            throw new InvalidOperationException(
                "Cette location a déjà été clôturée.");

        // Le retour ne peut pas précéder le début de la location.
        if (dateRetour.Date < location.DateDebut.Date)
            throw new DatesInvalidesException(
                "La date de retour ne peut pas être antérieure à la date de début.");

        if (dateRetour > DateTime.Now)
            throw new DatesInvalidesException(
                "La date de retour ne peut pas être dans le futur.");

        // Vérifie l'intégrité de la référence avant de clôturer la location.
        Vehicule vehicule = _vehiculeRepository.GetById(location.IdVehicule)
            ?? throw new VehiculeIntrouvableException(location.IdVehicule);

        // Repère les réservations ouvertes qui chevauchent l'occupation réelle, bornes inclusives.
        List<Location> reservationsEnConflit = _locationRepository
            .GetByVehicule(location.IdVehicule)
            .Where(reservation =>
                reservation.Id != location.Id &&
                reservation.DateRetour is null &&
                reservation.DateDebut.Date <= dateRetour.Date &&
                reservation.DateFinPrevue.Date >= location.DateDebut.Date)
            .ToList();

        // Le tarif sauvegardé à la réservation protège le montant convenu.
        DateTime dateFacturation = dateRetour.Date > location.DateFinPrevue.Date
            ? dateRetour.Date
            : location.DateFinPrevue.Date;

        int nombreJours =
            (dateFacturation - location.DateDebut.Date).Days + 1;

        location.MontantTotal = nombreJours * location.TarifJournalier;
        location.DateRetour = dateRetour;

        if (!_locationRepository.Modifier(location))
            throw new LocationIntrouvableException(idLocation);

        // Actualise le statut du véhicule après son retour.
        MettreAJourStatutVehicule(vehicule);

        return new ResultatRetourLocation(location, reservationsEnConflit);
    }

    // Récupère toutes les locations qui n'ont pas encore été clôturées.
    public List<Location> GetEnCours()
    {
        return _locationRepository.GetEnCours();
    }
    // Récupère l'historique des locations d'un client.
    public List<Location> GetHistoriqueByClient(int idClient)
    {
        // Vérifie d'abord que le client existe.
        _ = _clientRepository.GetById(idClient)
            ?? throw new ClientIntrouvableException(idClient);

        return _locationRepository.GetByClient(idClient);
    }
    // Récupère l'historique des locations d'un véhicule.
    public List<Location> GetHistoriqueByVehicule(int idVehicule)
    {
        // Vérifie que le véhicule existe avant de consulter son historique.
        _ = _vehiculeRepository.GetById(idVehicule)
            ?? throw new VehiculeIntrouvableException(idVehicule);

        return _locationRepository.GetByVehicule(idVehicule);
    }
    // Seules les locations effectivement retournées constituent du chiffre d'affaires.
    public decimal GetChiffreAffairesTotal()
    {
        return _locationRepository.GetAll()
            .Where(location => location.DateRetour is not null)
            .Sum(location => location.MontantTotal);
    }

    public decimal GetMontantPrevisionnelLocationsOuvertes()
    {
        return _locationRepository.GetEnCours()
            .Sum(location => location.MontantTotal);
    }

    // Synchronise le statut du véhicule avec ses locations non retournées.
    private void MettreAJourStatutVehicule(Vehicule vehicule)
    {
        // Ne modifie jamais le statut d'un véhicule en maintenance.
        if (vehicule.Statut == StatutVehicule.EnMaintenance)
            return;

        bool locationEnCours = _locationRepository
            .GetByVehicule(vehicule.Id)
            .Any(location =>
                location.DateRetour == null &&
                location.DateDebut.Date <= DateTime.Today);

        vehicule.Statut = locationEnCours
            ? StatutVehicule.Loue
            : StatutVehicule.Disponible;

        if (!_vehiculeRepository.Modifier(vehicule))
            throw new VehiculeIntrouvableException(vehicule.Id);
    }

    // Actualise le statut d'un véhicule à partir de ses locations.
    public void ActualiserStatutVehicule(int idVehicule)
    {
        Vehicule vehicule = _vehiculeRepository.GetById(idVehicule)
            ?? throw new VehiculeIntrouvableException(idVehicule);

        MettreAJourStatutVehicule(vehicule);
    }
}

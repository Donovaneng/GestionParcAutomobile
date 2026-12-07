using System;
using GestionParcAutomobile.Models;
using GestionParcAutomobile.Services;
using GestionParcAutomobile.Views;

namespace GestionParcAutomobile.Controllers
{
    // ContrÙleur locations : gËre la crÈation de location, le retour et les statistiques.
    public class LocationController
    {
        private readonly LocationView _view;
        private readonly ILocationService _locationService;

        // Injection de la vue et du service de location.
        public LocationController(LocationView view, ILocationService locationService)
        {
            _view = view;
            _locationService = locationService;
        }

        // Boucle principale du sous-menu locations.
        public void Executer()
        {
            bool continuer = true;
            while (continuer)
            {
                string choix = _view.AfficherMenu();
                switch (choix)
                {
                    case "1":
                        CreerLocation();
                        break;
                    case "2":
                        RetournerVehicule();
                        break;
                    case "3":
                        ListerEnCours();
                        break;
                    case "4":
                        AfficherStatistiques();
                        break;
                    case "0":
                        continuer = false;
                        break;
                    default:
                        _view.AfficherErreur("Choix invalide.");
                        break;
                }
            }
        }

        // CrÈe une location et gËre toutes les exceptions mÈtier liÈes au client,
        // au vÈhicule, ‡ sa disponibilitÈ ou aux dates.
        private void CreerLocation()
        {
            try
            {
                var saisie = _view.SaisirNouvelleLocation();
                Location loc = _locationService.Louer(
                    saisie.idClient,
                    saisie.idVehicule,
                    saisie.dateDebut,
                    saisie.dateFinPrevue);
                _view.AfficherSucces($"Location #{loc.Id} creee. Montant calcule : {loc.MontantTotal}");
            }
            catch (ClientIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
            catch (VehiculeIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
            catch (VehiculeIndisponibleException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
            catch (DatesInvalidesException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // Enregistre le retour d'un v√©hicule et affiche le montant total mis √† jour.
        private void RetournerVehicule()
        {
            try
            {
                int idLocation = _view.LireEntier("ID de la location : ");
                DateTime dateRetour = _view.SaisirDateRetour();
                ResultatRetourLocation resultat =
                    _locationService.Retourner(idLocation, dateRetour);
                _view.AfficherSucces(
                    $"Retour enregistre. Montant total : {resultat.Location.MontantTotal}");
                if (resultat.ConflitReservation)
                {
                    string ids = string.Join(
                        ", ",
                        resultat.ReservationsEnConflit.Select(reservation => reservation.Id));
                    _view.AfficherErreur(
                        $"Conflit avec les r√©servations suivantes, conserv√©es : {ids}.");
                }
            }
            catch (Exception ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // Affiche la liste des locations actuellement en cours.
        private void ListerEnCours()
        {
            _view.AfficherLocations(_locationService.GetEnCours());
        }

        // RÈcupËre le chiffre d'affaires total et le nombre de locations en cours pour les afficher.
        private void AfficherStatistiques()
        {
            decimal ca = _locationService.GetChiffreAffairesTotal();
            int enCours = _locationService.GetEnCours().Count;
            _view.AfficherStatistiques(ca, enCours);
        }
    }
}
using System;
using GestionParcAutomobile.Models;
using GestionParcAutomobile.Services;
using GestionParcAutomobile.Views;
using GestionParcAutomobile.Exceptions;

namespace GestionParcAutomobile.Controllers
{
    // Contr�leur locations : g�re la cr�ation de location, le retour et les statistiques.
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

        // Cr�e une location et g�re toutes les exceptions m�tier li�es au client,
        // au v�hicule, � sa disponibilit� ou aux dates.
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

        // Enregistre le retour d'un véhicule et affiche le montant total mis à jour.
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
                        $"Conflit avec les réservations suivantes, conservées : {ids}.");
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

        // R�cup�re le chiffre d'affaires total et le nombre de locations en cours pour les afficher.
        private void AfficherStatistiques()
        {
            decimal ca = _locationService.GetChiffreAffairesTotal();
            int enCours = _locationService.GetEnCours().Count;
            _view.AfficherStatistiques(ca, enCours);
        }
    }
}
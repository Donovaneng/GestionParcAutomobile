using System;
using GestionParcAutomobile.Models;
using GestionParcAutomobile.Services;
using GestionParcAutomobile.Views;

namespace GestionParcAutomobile.Controllers
{
    // Contrôleur véhicules 
    public class VehiculeController
    {
        private readonly VehiculeView _view;
        private readonly IVehiculeService _vehiculeService;
        private readonly IMaintenanceService _maintenanceService;
        private readonly ILocationService _locationService;

        // Injection des dépendances via le constructeur
        public VehiculeController(
            VehiculeView view,
            IVehiculeService vehiculeService,
            IMaintenanceService maintenanceService,
            ILocationService locationService)
        {
            _view = view;
            _vehiculeService = vehiculeService;
            _maintenanceService = maintenanceService;
            _locationService = locationService;
        }

        // Boucle principale du sous-menu véhicules.
        public void Executer()
        {
            bool continuer = true;
            while (continuer)
            {
                string choix = _view.AfficherMenu();
                switch (choix)
                {
                    case "1":
                        Ajouter();
                        break;
                    case "2":
                        ListerTous();
                        break;
                    case "3":
                        ConsulterParId();
                        break;
                    case "4":
                        ListerDisponibles();
                        break;
                    case "5":
                        Rechercher();
                        break;
                    case "6":
                        Modifier();
                        break;
                    case "7":
                        Supprimer();
                        break;
                    case "8":
                        EnregistrerMaintenance();
                        break;
                    case "9":
                        VoirHistorique();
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

        // Demande la saisie d'un véhicule à la vue et délègue l'ajout au service.
        private void Ajouter()
        {
            try
            {
                Vehicule v = _view.SaisirVehicule();
                _vehiculeService.Ajouter(v);
                _view.AfficherSucces("Vehicule ajoute.");
            }
            catch (ImmatriculationDejaExistanteException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
            catch (Exception ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // Récupère et affiche tous les véhicules du parc.
        private void ListerTous()
        {
            _view.AfficherListe(_vehiculeService.GetAll());
        }

        // Consulte un véhicule par son ID et gère le cas où il n'existe pas.
        private void ConsulterParId()
        {
            try
            {
                int id = _view.LireEntier("ID du vehicule : ");
                Vehicule v = _vehiculeService.GetById(id);
                _view.AfficherVehicule(v);
            }
            catch (VehiculeIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // Affiche les véhicules disponibles à la location.
        private void ListerDisponibles()
        {
            _view.AfficherListe(_vehiculeService.GetDisponibles());
        }

        // Transmet les critères optionnels (marque, modèle, statut, prix max) au service.
        private void Rechercher()
        {
            var criteres = _view.SaisirCriteresRecherche();
            var resultats = _vehiculeService.Rechercher(
                criteres.marque,
                criteres.modele,
                criteres.statut,
                criteres.prixMax);
            _view.AfficherListe(resultats);
        }

        // Récupère le véhicule existant, applique les modifications saisies et demande la mise à jour.
        private void Modifier()
        {
            try
            {
                int id = _view.LireEntier("ID du vehicule a modifier : ");
                Vehicule existant = _vehiculeService.GetById(id);
                Vehicule modifie = _view.SaisirVehicule(existant);
                _vehiculeService.Modifier(modifie);
                _view.AfficherSucces("Vehicule modifie.");
            }
            catch (VehiculeIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
            catch (ImmatriculationDejaExistanteException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
            catch (Exception ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // Demande la suppression d'un véhicule et intercepte les erreurs métier (introuvable ou loué).
        private void Supprimer()
        {
            try
            {
                int id = _view.LireEntier("ID du vehicule a supprimer : ");
                _vehiculeService.Supprimer(id);
                _view.AfficherSucces("Vehicule supprime.");
            }
            catch (VehiculeIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // Enregistre une maintenance pour un véhicule via le service de maintenance.
        private void EnregistrerMaintenance()
        {
            try
            {
                int idVehicule = _view.LireEntier("ID du vehicule en maintenance : ");
                var infos = _view.SaisirMaintenance();
                _maintenanceService.EnregistrerMaintenance(idVehicule, infos.type, infos.cout);
                _view.AfficherSucces("Maintenance enregistree ; vehicule passe en maintenance.");
            }
            catch (VehiculeIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
            catch (Exception ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // Vérifie l'existence du véhicule puis affiche l'historique de ses locations.
        private void VoirHistorique()
        {
            try
            {
                int idVehicule = _view.LireEntier("ID du vehicule : ");
                _vehiculeService.GetById(idVehicule);
                _view.AfficherHistoriqueLocations(_locationService.GetHistoriqueByVehicule(idVehicule));
            }
            catch (VehiculeIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }
    }
}
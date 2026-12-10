using System;
using System.Collections.Generic;
using GestionParcAutomobile.Models;
using GestionParcAutomobile.Services;
using GestionParcAutomobile.Views;
using GestionParcAutomobile.Exceptions;

namespace GestionParcAutomobile.Controllers
{
    // Contrôleur dédié à la gestion des maintenances (RF7).
    public class MaintenanceController
    {
        private readonly MaintenanceView _view;
        private readonly IMaintenanceService _maintenanceService;
        private readonly IVehiculeService _vehiculeService;

        // Injection des dépendances via le constructeur
        public MaintenanceController(MaintenanceView view, IMaintenanceService maintenanceService, IVehiculeService vehiculeService)
        {
            _view = view;
            _maintenanceService = maintenanceService;
            _vehiculeService = vehiculeService;
        }

        // Boucle principale du sous-menu maintenances.
        public void Executer()
        {
            bool continuer = true;
            while (continuer)
            {
                string choix = _view.AfficherMenu();
                switch (choix)
                {
                    case "1":
                        EnregistrerMaintenance();
                        break;
                    case "2":
                        ListerToutes();
                        break;
                    case "3":
                        ConsulterParVehicule();
                        break;
                    case "4":
                        TerminerMaintenance();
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

        // Saisit une nouvelle maintenance et la délègue au service.
        private void EnregistrerMaintenance()
        {
            try
            {
                int idVehicule = _view.LireEntier("ID du véhicule : ");
                _vehiculeService.GetById(idVehicule); // 404 si le véhicule n'existe pas
                var saisie = _view.SaisirMaintenance();
                _maintenanceService.EnregistrerMaintenance(idVehicule, saisie.type, saisie.cout);
                _view.AfficherSucces("Maintenance enregistrée ; véhicule passé en maintenance.");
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

        // Affiche toutes les maintenances.
        private void ListerToutes()
        {
            var maintenances = _maintenanceService.GetAll();
            if (maintenances.Count > 0)
            {
                _view.AfficherTableau(maintenances);
            }
            else
            {
                _view.AfficherListe(maintenances);
            }
        }

        // Affiche les maintenances d'un véhicule précis.
        private void ConsulterParVehicule()
        {
            try
            {
                int idVehicule = _view.LireEntier("ID du véhicule : ");
                _vehiculeService.GetById(idVehicule); // 404 si le véhicule n'existe pas
                var maintenances = _maintenanceService.GetByVehicule(idVehicule);
                if (maintenances.Count == 0)
                {
                    _view.AfficherErreur("Aucune maintenance pour ce véhicule.");
                }
                else
                {
                    _view.AfficherTableau(maintenances);
                }
            }
            catch (VehiculeIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // Termine une maintenance : le véhicule passe à Disponible.
        private void TerminerMaintenance()
        {
            try
            {
                // Le service clôture la maintenance active du véhicule (pas par ID de maintenance).
                int idVehicule = _view.LireEntier("ID du véhicule dont la maintenance est terminée : ");
                Maintenance maintenance = _maintenanceService.TerminerMaintenance(idVehicule);
                _view.AfficherSucces($"Maintenance #{maintenance.Id} terminée. Le véhicule est de nouveau utilisable.");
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
    }
}
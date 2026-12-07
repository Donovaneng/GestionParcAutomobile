using System;
using GestionParcAutomobile.Models;
using GestionParcAutomobile.Services;
using GestionParcAutomobile.Views;
using GestionParcAutomobile.Exceptions;

namespace GestionParcAutomobile.Controllers
{
    // Contr�leur clients
    public class ClientController
    {
        private readonly ClientView _view;
        private readonly IClientService _clientService;
        private readonly ILocationService _locationService;

        // Injection des d�pendances de la vue et des services n�cessaires.
        public ClientController(ClientView view, IClientService clientService, ILocationService locationService)
        {
            _view = view;
            _clientService = clientService;
            _locationService = locationService;
        }

        // Boucle principale du sous-menu clients.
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
                        RechercherParNom();
                        break;
                    case "5":
                        Modifier();
                        break;
                    case "6":
                        Supprimer();
                        break;
                    case "7":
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

        // Saisit un nouveau client et d�l�gue sa cr�ation au service.
        private void Ajouter()
        {
            try
            {
                Client c = _view.SaisirClient();
                _clientService.Ajouter(c);
                _view.AfficherSucces("Client ajoute.");
            }
            catch (Exception ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // Affiche tous les clients enregistr�s.
        private void ListerTous()
        {
            _view.AfficherListe(_clientService.GetAll());
        }

        // Recherche un client par identifiant et g�re l'absence �ventuelle.
        private void ConsulterParId()
        {
            try
            {
                int id = _view.LireId("consulter");
                _view.AfficherClient(_clientService.GetById(id));
            }
            catch (ClientIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // Recherche des clients par nom via le service.
        private void RechercherParNom()
        {
            string nom = _view.LireTexte("Nom a rechercher : ");
            _view.AfficherListe(_clientService.RechercherParNom(nom));
        }

        // Modifie les informations d'un client existant.
        private void Modifier()
        {
            try
            {
                int id = _view.LireId("modifier");
                Client existant = _clientService.GetById(id);
                Client modifie = _view.SaisirClient(existant);
                _clientService.Modifier(modifie);
                _view.AfficherSucces("Client modifie.");
            }
            catch (ClientIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
            catch (Exception ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // Supprime un client et intercepte les erreurs
        private void Supprimer()
        {
            try
            {
                int id = _view.LireId("supprimer");
                _clientService.Supprimer(id);
                _view.AfficherSucces("Client supprime.");
            }
            catch (ClientIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }

        // V�rifie que le client existe puis affiche l'historique de ses locations.
        private void VoirHistorique()
        {
            try
            {
                int idClient = _view.LireId("historique");
                _clientService.GetById(idClient);
                _view.AfficherHistoriqueLocations(_locationService.GetHistoriqueByClient(idClient));
            }
            catch (ClientIntrouvableException ex)
            {
                _view.AfficherErreur(ex.Message);
            }
        }
    }
}
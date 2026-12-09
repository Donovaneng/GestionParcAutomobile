
using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Services;

public interface IClientService
{
    // Ajoute un nouveau client.
    void Ajouter(Client client);

    // Retourne tous les clients.
    List<Client> GetAll();

    // Recherche un client par son identifiant.
    Client GetById(int id);

    // Recherche les clients par leur nom.
    List<Client> RechercherParNom(string nom);

    // Modifie un client existant.
    void Modifier(Client client);

    // Supprime un client par son identifiant.
    void Supprimer(int id);
}

using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Services;

public interface IClientService
{
    void Ajouter(Client client);
    List<Client> GetAll();
    Client GetById(int id);
    List<Client> RechercherParNom(string nom);
    void Modifier(Client client);
    void Supprimer(int id);
}
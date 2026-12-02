using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public interface IClientRepository
{
    void Ajouter(Client client);
    List<Client> GetAll();
    Client? GetById(int id);
    Client? GetByNumeroPermis(string numeroPermis);
    List<Client> RechercherParNom(string nom);
    bool Modifier(Client client);
    bool Supprimer(int id);
}
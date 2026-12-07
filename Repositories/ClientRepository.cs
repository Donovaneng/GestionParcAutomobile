using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly List<Client> _clients = new();
    private int _prochainId = 1;

    public void Ajouter(Client client)//ajouter un nouveau client à la liste
    {
        client.Id = _prochainId++;
        _clients.Add(Copier(client));
    }

    public List<Client> GetAll() => _clients.Select(Copier).ToList();//afficher la liste des clients en BD

    public Client? GetById(int id) =>//retrouver un  client via son id
        _clients.Where(c => c.Id == id).Select(Copier).FirstOrDefault();

    public Client? GetByNumeroPermis(string numeroPermis) =>//retrouver un client via son numero de permis
        string.IsNullOrWhiteSpace(numeroPermis)
            ? null
            : _clients
                .Where(c => string.Equals(
                    c.NumeroPermis?.Trim(),
                    numeroPermis.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                .Select(Copier)
                .FirstOrDefault();

    public List<Client> RechercherParNom(string nom) =>//rechercher un client par son nom
        _clients
            .Where(c => c.Nom.Contains(nom, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Nom)
            .Select(Copier)
            .ToList();

    public bool Modifier(Client client)//modifier les informations d'un client
    {
        int index = _clients.FindIndex(c => c.Id == client.Id);
        if (index < 0) return false;
        _clients[index] = Copier(client);
        return true;
    }

    public bool Supprimer(int id) => _clients.RemoveAll(c => c.Id == id) > 0;//supprimer un client en BD

    private static Client Copier(Client client) => new()
    {
        Id = client.Id,
        Nom = client.Nom,
        Prenom = client.Prenom,
        NumeroPermis = client.NumeroPermis,
        Telephone = client.Telephone
    };
}
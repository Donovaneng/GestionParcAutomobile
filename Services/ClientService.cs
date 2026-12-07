using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;
using GestionParcAutomobile.Exceptions;

namespace GestionParcAutomobile.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _repository;

    public ClientService(IClientRepository repository)
    {
        _repository = repository;
    }

    public void Ajouter(Client client) => _repository.Ajouter(client);

    public List<Client> GetAll() => _repository.GetAll();

    public Client GetById(int id)
    {
        var client = _repository.GetById(id);
        if (client == null) throw new ClientIntrouvableException($"Client #{id} introuvable.");
        return client;
    }

    public List<Client> RechercherParNom(string nom) => _repository.RechercherParNom(nom);

    public void Modifier(Client client)
    {
        if (!_repository.Modifier(client))
            throw new ClientIntrouvableException($"Client #{client.Id} introuvable.");
    }

    public void Supprimer(int id)
    {
        if (!_repository.Supprimer(id))
            throw new ClientIntrouvableException($"Client #{id} introuvable.");
    }
}

using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;
using GestionParcAutomobile.Exceptions;

namespace GestionParcAutomobile.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;
    private readonly ILocationRepository _locationRepository;

    // Injection des repositories nécessaires.
    public ClientService(
        IClientRepository clientRepository,
        ILocationRepository locationRepository)
    {
        _clientRepository = clientRepository
            ?? throw new ArgumentNullException(nameof(clientRepository));

        _locationRepository = locationRepository
            ?? throw new ArgumentNullException(nameof(locationRepository));
    }

    // Ajoute un client après vérification de son numéro de permis.
    public void Ajouter(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        ValiderEtNormaliser(client);

        if (_clientRepository.GetByNumeroPermis(client.NumeroPermis) is not null)
            throw new NumeroPermisDejaExistantException(client.NumeroPermis);

        _clientRepository.Ajouter(client);
    }

    public List<Client> GetAll()
    {
        return _clientRepository.GetAll();
    }

    public Client GetById(int id)
    {
        return _clientRepository.GetById(id)
            ?? throw new ClientIntrouvableException(id);
    }

    public List<Client> RechercherParNom(string nom)
    {
        return _clientRepository.RechercherParNom(nom);
    }

    public void Modifier(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        ValiderEtNormaliser(client);

        _ = GetById(client.Id);

        Client? existant =
            _clientRepository.GetByNumeroPermis(client.NumeroPermis);

        if (existant is not null && existant.Id != client.Id)
            throw new NumeroPermisDejaExistantException(client.NumeroPermis);

        if (!_clientRepository.Modifier(client))
            throw new ClientIntrouvableException(client.Id);
    }

    // Empêche la suppression d'un client ayant déjà effectué des locations.
    public void Supprimer(int id)
    {
        _ = GetById(id);

        bool possedeLocations =
            _locationRepository.GetByClient(id).Count > 0;

        if (possedeLocations)
            throw new InvalidOperationException(
                "Impossible de supprimer un client possédant un historique de locations.");

        if (!_clientRepository.Supprimer(id))
            throw new ClientIntrouvableException(id);
    }

    private static void ValiderEtNormaliser(Client client)
    {
        if (string.IsNullOrWhiteSpace(client.Nom))
            throw new ArgumentException("Le nom est obligatoire.", nameof(client));
        if (string.IsNullOrWhiteSpace(client.Prenom))
            throw new ArgumentException("Le prénom est obligatoire.", nameof(client));
        if (string.IsNullOrWhiteSpace(client.NumeroPermis))
            throw new ArgumentException(
                "Le numéro de permis est obligatoire.",
                nameof(client));
        if (string.IsNullOrWhiteSpace(client.Telephone))
            throw new ArgumentException("Le téléphone est obligatoire.", nameof(client));

        client.Nom = client.Nom.Trim();
        client.Prenom = client.Prenom.Trim();
        client.NumeroPermis = client.NumeroPermis.Trim();
        client.Telephone = client.Telephone.Trim();
    }
}

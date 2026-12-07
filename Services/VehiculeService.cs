using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;
using GestionParcAutomobile.Exceptions;

namespace GestionParcAutomobile.Services;

public class VehiculeService : IVehiculeService
{
    private readonly IVehiculeRepository _repository;

    public VehiculeService(IVehiculeRepository repository)
    {
        _repository = repository;
    }

    public void Ajouter(Vehicule vehicule)
    {
        if (_repository.GetByImmatriculation(vehicule.Immatriculation) != null)
            throw new ImmatriculationDejaExistanteException($"L'immatriculation '{vehicule.Immatriculation}' existe déjà.");
        _repository.Ajouter(vehicule);
    }

    public List<Vehicule> GetAll() => _repository.GetAll();

    public Vehicule GetById(int id)
    {
        var vehicule = _repository.GetById(id);
        if (vehicule == null) throw new VehiculeIntrouvableException($"Véhicule #{id} introuvable.");
        return vehicule;
    }

    public List<Vehicule> GetDisponibles() => _repository.GetDisponibles();

    public List<Vehicule> Rechercher(string? marque, string? modele, StatutVehicule? statut, decimal? prixMax)
        => _repository.Rechercher(marque, modele, statut, prixMax);

    public void Modifier(Vehicule vehicule)
    {
        var existant = _repository.GetById(vehicule.Id);
        if (existant == null) throw new VehiculeIntrouvableException($"Véhicule #{vehicule.Id} introuvable.");

        // Vérifier unicité immatriculation si changée
        if (!existant.Immatriculation.Equals(vehicule.Immatriculation, StringComparison.OrdinalIgnoreCase))
        {
            var doublon = _repository.GetByImmatriculation(vehicule.Immatriculation);
            if (doublon != null && doublon.Id != vehicule.Id)
                throw new ImmatriculationDejaExistanteException($"L'immatriculation '{vehicule.Immatriculation}' existe déjà.");
        }

        if (!_repository.Modifier(vehicule))
            throw new VehiculeIntrouvableException($"Véhicule #{vehicule.Id} introuvable.");
    }

    public void Supprimer(int id)
    {
        var vehicule = _repository.GetById(id);
        if (vehicule == null) throw new VehiculeIntrouvableException($"Véhicule #{id} introuvable.");
        if (vehicule.Statut == StatutVehicule.Loue)
            throw new InvalidOperationException("Impossible de supprimer un véhicule en location.");
        if (!_repository.Supprimer(id))
            throw new VehiculeIntrouvableException($"Véhicule #{id} introuvable.");
    }
}
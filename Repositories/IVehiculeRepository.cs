using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public interface IVehiculeRepository
{
    void Ajouter(Vehicule vehicule);
    List<Vehicule> GetAll();
    Vehicule? GetById(int id);
    Vehicule? GetByImmatriculation(string immatriculation);
    List<Vehicule> GetDisponibles();
    List<Vehicule> Rechercher(string? marque, string? modele, StatutVehicule? statut, decimal? prixMax);
    bool Modifier(Vehicule vehicule);
    bool Supprimer(int id);
}
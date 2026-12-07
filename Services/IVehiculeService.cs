using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Services;

public interface IVehiculeService
{
    void Ajouter(Vehicule vehicule);
    List<Vehicule> GetAll();
    Vehicule GetById(int id);
    List<Vehicule> GetDisponibles();
    List<Vehicule> Rechercher(string? marque, string? modele, StatutVehicule? statut, decimal? prixMax);
    void Modifier(Vehicule vehicule);
    void Supprimer(int id);
}
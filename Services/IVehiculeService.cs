
using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Services;

// Interface qui définit les opérations que le service des véhicules doit fournir.
public interface IVehiculeService
{
    void Ajouter(Vehicule vehicule);
    List<Vehicule> GetAll();

    Vehicule GetById(int id);

    // Retourne uniquement les véhicules disponibles.
    List<Vehicule> GetDisponibles();

    List<Vehicule> Rechercher(
        string? marque,
        string? modele,
        StatutVehicule? statut,
        decimal? prixMax);

    void Modifier(Vehicule vehicule);

    void Supprimer(int id);
}

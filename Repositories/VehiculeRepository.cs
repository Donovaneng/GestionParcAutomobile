using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public class VehiculeRepository : IVehiculeRepository
{
    private readonly List<Vehicule> _vehicules = new();
    private int _prochainId = 1;

    public void Ajouter(Vehicule vehicule) //Ajouter un nouveau vehicule à la liste
    {
        vehicule.Id = _prochainId++;
        _vehicules.Add(vehicule);
    }

    public List<Vehicule> GetAll() => _vehicules.ToList(); //retourner la liste des vehicules

    public Vehicule? GetById(int id) => //retrouver un vehicule via son id
        _vehicules.FirstOrDefault(v => v.Id == id);

    public Vehicule? GetByImmatriculation(string immatriculation) =>//retrouver un vehicule via son immatriculation
        _vehicules.FirstOrDefault(v =>
            v.Immatriculation.Equals(immatriculation, StringComparison.OrdinalIgnoreCase));

    public List<Vehicule> GetDisponibles() =>//afficher la liste des vehicules dispo
        _vehicules.Where(v => v.Statut == StatutVehicule.Disponible).ToList();

    public List<Vehicule> Rechercher(string? marque, string? modele, StatutVehicule? statut, decimal? prixMax) =>
        _vehicules//recherche filtrée d'un vehicule 
            .Where(v =>
                (string.IsNullOrWhiteSpace(marque) || v.Marque.Contains(marque, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(modele) || v.Modele.Contains(modele, StringComparison.OrdinalIgnoreCase)) &&
                (statut == null || v.Statut == statut) &&
                (prixMax == null || v.PrixParJour <= prixMax))
            .OrderBy(v => v.PrixParJour)
            .ToList();

    public bool Modifier(Vehicule vehicule)//modifier l'enregistrement d un vehicule
    {
        int index = _vehicules.FindIndex(v => v.Id == vehicule.Id);
        if (index < 0) return false;
        _vehicules[index] = vehicule;
        return true;
    }

    public bool Supprimer(int id) => _vehicules.RemoveAll(v => v.Id == id) > 0;//supprimer un vehicule
}
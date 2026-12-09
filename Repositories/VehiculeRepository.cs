using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public class VehiculeRepository : IVehiculeRepository
{
    private readonly List<Vehicule> _vehicules = new();
    private int _prochainId = 1;

    public void Ajouter(Vehicule vehicule) //Ajouter un nouveau vehicule à la liste
    {
        vehicule.Id = _prochainId++;
        _vehicules.Add(Copier(vehicule));
    }

    public List<Vehicule> GetAll() => _vehicules.Select(Copier).ToList(); //retourner la liste des vehicules

    public Vehicule? GetById(int id) => //retrouver un vehicule via son id
        _vehicules.Where(v => v.Id == id).Select(Copier).FirstOrDefault();

    public Vehicule? GetByImmatriculation(string immatriculation) =>//retrouver un vehicule via son immatriculation
        string.IsNullOrWhiteSpace(immatriculation)
            ? null
            : _vehicules
                .Where(v => string.Equals(
                    v.Immatriculation?.Trim(),
                    immatriculation.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                .Select(Copier)
                .FirstOrDefault();

    public List<Vehicule> GetDisponibles() =>//afficher la liste des vehicules dispo
        _vehicules.Where(v => v.Statut == StatutVehicule.Disponible)
            .Select(Copier)
            .ToList();

    public List<Vehicule> Rechercher(string? marque, string? modele, StatutVehicule? statut, decimal? prixMax) =>
        _vehicules//recherche filtrée d'un vehicule 
            .Where(v =>
                (string.IsNullOrWhiteSpace(marque) || v.Marque.Contains(marque, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(modele) || v.Modele.Contains(modele, StringComparison.OrdinalIgnoreCase)) &&
                (statut == null || v.Statut == statut) &&
                (prixMax == null || v.PrixParJour <= prixMax))
            .OrderBy(v => v.PrixParJour)
            .Select(Copier)
            .ToList();

    public bool Modifier(Vehicule vehicule)//modifier l'enregistrement d un vehicule
    {
        int index = _vehicules.FindIndex(v => v.Id == vehicule.Id);
        if (index < 0) return false;
        _vehicules[index] = Copier(vehicule);
        return true;
    }

    public bool Supprimer(int id) => _vehicules.RemoveAll(v => v.Id == id) > 0;//supprimer un vehicule

    private static Vehicule Copier(Vehicule vehicule) => new()
    {
        Id = vehicule.Id,
        Immatriculation = vehicule.Immatriculation,
        Marque = vehicule.Marque,
        Modele = vehicule.Modele,
        Annee = vehicule.Annee,
        Kilometrage = vehicule.Kilometrage,
        PrixParJour = vehicule.PrixParJour,
        Statut = vehicule.Statut
    };
}
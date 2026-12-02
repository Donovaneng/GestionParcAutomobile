using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public class LocationRepository : ILocationRepository
{
    private readonly List<Location> _locations = new();
    private int _prochainId = 1;

    public void Ajouter(Location location)//ajouter une location
    {
        location.Id = _prochainId++;
        _locations.Add(location);
    }

    public List<Location> GetAll() => _locations.ToList();//afficher la liste des locations

    public Location? GetById(int id) =>//retrouver une location via son id
        _locations.FirstOrDefault(l => l.Id == id);

    public List<Location> GetByClient(int idClient) =>//afficher l'historique des locations d'un client précis
        _locations.Where(l => l.IdClient == idClient)
                  .OrderByDescending(l => l.DateDebut)
                  .ToList();

    public List<Location> GetByVehicule(int idVehicule) =>//retouver l'historique des locations d'un vehicule précis
        _locations.Where(l => l.IdVehicule == idVehicule)
                  .OrderByDescending(l => l.DateDebut)
                  .ToList();

    public List<Location> GetEnCours() =>//afficher les locations en cours
        _locations.Where(l => l.DateRetour == null).ToList();

    public bool Modifier(Location location)//modifier l'enregistrement d'une location
    {
        int index = _locations.FindIndex(l => l.Id == location.Id);
        if (index < 0) return false;
        _locations[index] = location;
        return true;
    }
}
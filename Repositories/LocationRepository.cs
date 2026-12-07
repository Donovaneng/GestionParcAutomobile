using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public class LocationRepository : ILocationRepository
{
    private readonly List<Location> _locations = new();
    private int _prochainId = 1;

    public void Ajouter(Location location)//ajouter une location
    {
        location.Id = _prochainId++;
        _locations.Add(Copier(location));
    }

    public List<Location> GetAll() => _locations.Select(Copier).ToList();//afficher la liste des locations

    public Location? GetById(int id) =>//retrouver une location via son id
        _locations.Where(l => l.Id == id).Select(Copier).FirstOrDefault();

    public List<Location> GetByClient(int idClient) =>//afficher l'historique des locations d'un client précis
        _locations.Where(l => l.IdClient == idClient)
                  .OrderByDescending(l => l.DateDebut)
                  .Select(Copier)
                  .ToList();

    public List<Location> GetByVehicule(int idVehicule) =>//retouver l'historique des locations d'un vehicule précis
        _locations.Where(l => l.IdVehicule == idVehicule)
                  .OrderByDescending(l => l.DateDebut)
                  .Select(Copier)
                  .ToList();

    public List<Location> GetEnCours() =>//afficher les locations en cours
        _locations.Where(l => l.DateRetour == null).Select(Copier).ToList();

    public bool Modifier(Location location)//modifier l'enregistrement d'une location
    {
        int index = _locations.FindIndex(l => l.Id == location.Id);
        if (index < 0) return false;
        _locations[index] = Copier(location);
        return true;
    }

    private static Location Copier(Location location) => new()
    {
        Id = location.Id,
        IdVehicule = location.IdVehicule,
        IdClient = location.IdClient,
        DateDebut = location.DateDebut,
        DateFinPrevue = location.DateFinPrevue,
        DateRetour = location.DateRetour,
        TarifJournalier = location.TarifJournalier,
        MontantTotal = location.MontantTotal
    };
}
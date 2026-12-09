using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public class MaintenanceRepository : IMaintenanceRepository
{
    private readonly List<Maintenance> _maintenances = new();
    private int _prochainId = 1;

    public void Ajouter(Maintenance maintenance)//ajouter une maintenance
    {
        maintenance.Id = _prochainId++;
        _maintenances.Add(Copier(maintenance));
    }

    public bool Modifier(Maintenance maintenance)
    {
        int index = _maintenances.FindIndex(m => m.Id == maintenance.Id);
        if (index < 0)
            return false;

        _maintenances[index] = Copier(maintenance);
        return true;
    }

    public List<Maintenance> GetAll() => _maintenances.Select(Copier).ToList();//afficher la liste des maintenances

    public Maintenance? GetById(int id) =>//retouver une maintenance via son id
        _maintenances.Where(m => m.Id == id).Select(Copier).FirstOrDefault();

    public List<Maintenance> GetByVehicule(int idVehicule) =>//retrouver une maintenance via le vehicule concerné
        _maintenances.Where(m => m.IdVehicule == idVehicule)
            .Select(Copier)
            .ToList();

    public List<Maintenance> GetEnCours() =>
        _maintenances.Where(m => m.DateFin is null).Select(Copier).ToList();

    public List<Maintenance> GetTerminees() =>
        _maintenances.Where(m => m.DateFin is not null).Select(Copier).ToList();

    private static Maintenance Copier(Maintenance maintenance) => new()
    {
        Id = maintenance.Id,
        IdVehicule = maintenance.IdVehicule,
        Type = maintenance.Type,
        Date = maintenance.Date,
        DateFin = maintenance.DateFin,
        Cout = maintenance.Cout
    };
}
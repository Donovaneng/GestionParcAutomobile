using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public class MaintenanceRepository : IMaintenanceRepository
{
    private readonly List<Maintenance> _maintenances = new();
    private int _prochainId = 1;

    public void Ajouter(Maintenance maintenance)//ajouter une maintenance
    {
        maintenance.Id = _prochainId++;
        _maintenances.Add(maintenance);
    }

    public List<Maintenance> GetAll() => _maintenances.ToList();//afficher la liste des maintenances

    public Maintenance? GetById(int id) =>//retouver une maintenance via son id
        _maintenances.FirstOrDefault(m => m.Id == id);

    public List<Maintenance> GetByVehicule(int idVehicule) =>//retrouver une maintenance via le vehicule concerné
        _maintenances.Where(m => m.IdVehicule == idVehicule).ToList();
}
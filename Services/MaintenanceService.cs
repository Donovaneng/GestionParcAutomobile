using GestionParcAutomobile.Models;
using GestionParcAutomobile.Repositories;
using GestionParcAutomobile.Exceptions;

namespace GestionParcAutomobile.Services;

public class MaintenanceService : IMaintenanceService
{
    private readonly IMaintenanceRepository _maintenanceRepo;
    private readonly IVehiculeRepository _vehiculeRepo;

    public MaintenanceService(IMaintenanceRepository maintenanceRepo, IVehiculeRepository vehiculeRepo)
    {
        _maintenanceRepo = maintenanceRepo;
        _vehiculeRepo = vehiculeRepo;
    }

    public void EnregistrerMaintenance(int idVehicule, string type, decimal cout)
    {
        var vehicule = _vehiculeRepo.GetById(idVehicule);
        if (vehicule == null) throw new VehiculeIntrouvableException($"Véhicule #{idVehicule} introuvable.");

        var maintenance = new Maintenance
        {
            IdVehicule = idVehicule,
            Type = type,
            Date = DateTime.Now,
            Cout = cout
        };

        _maintenanceRepo.Ajouter(maintenance);

        // Passer le véhicule en maintenance
        vehicule.Statut = StatutVehicule.EnMaintenance;
        _vehiculeRepo.Modifier(vehicule);
    }

    public List<Maintenance> GetAll() => _maintenanceRepo.GetAll();

    public List<Maintenance> GetByVehicule(int idVehicule) => _maintenanceRepo.GetByVehicule(idVehicule);

    public Maintenance GetById(int id)
    {
        var m = _maintenanceRepo.GetById(id);
        if (m == null) throw new MaintenanceIntrouvableException($"Maintenance #{id} introuvable.");
        return m;
    }

    public void MarquerTerminee(int idMaintenance)
    {
        var maintenance = _maintenanceRepo.GetById(idMaintenance);
        if (maintenance == null) throw new MaintenanceIntrouvableException($"Maintenance #{idMaintenance} introuvable.");

        // Remettre le véhicule disponible
        var vehicule = _vehiculeRepo.GetById(maintenance.IdVehicule);
        if (vehicule != null && vehicule.Statut == StatutVehicule.EnMaintenance)
        {
            vehicule.Statut = StatutVehicule.Disponible;
            _vehiculeRepo.Modifier(vehicule);
        }
    }

    public decimal GetCoutTotal() => _maintenanceRepo.GetAll().Sum(m => m.Cout);
}
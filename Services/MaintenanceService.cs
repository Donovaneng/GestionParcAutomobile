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
}
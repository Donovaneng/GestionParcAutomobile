using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Services;

public interface IMaintenanceService
{
    void EnregistrerMaintenance(int idVehicule, string type, decimal cout);
}
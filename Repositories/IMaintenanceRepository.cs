using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public interface IMaintenanceRepository
{
    void Ajouter(Maintenance maintenance);
    List<Maintenance> GetAll();
    Maintenance? GetById(int id);
    List<Maintenance> GetByVehicule(int idVehicule);
}
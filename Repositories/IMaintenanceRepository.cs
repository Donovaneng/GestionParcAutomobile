using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public interface IMaintenanceRepository
{
    void Ajouter(Maintenance maintenance);
    bool Modifier(Maintenance maintenance);
    List<Maintenance> GetAll();
    Maintenance? GetById(int id);
    List<Maintenance> GetByVehicule(int idVehicule);
    List<Maintenance> GetEnCours();
    List<Maintenance> GetTerminees();
}
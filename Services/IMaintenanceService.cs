using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Services;
public interface IMaintenanceService
{
    // Expose l'historique et ses états sans laisser l'API accéder au repository.
    List<Maintenance> GetAll();
    List<Maintenance> GetByVehicule(int idVehicule);
    List<Maintenance> GetEnCours();
    List<Maintenance> GetTerminees();

    void EnregistrerMaintenance(int idVehicule, string type, decimal cout);

    // Clôture la maintenance active et retourne son enregistrement mis à jour.
    Maintenance TerminerMaintenance(int idVehicule);
}
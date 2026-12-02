using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Repositories;

public interface ILocationRepository
{
    void Ajouter(Location location);
    List<Location> GetAll();
    Location? GetById(int id);
    List<Location> GetByClient(int idClient);
    List<Location> GetByVehicule(int idVehicule);
    List<Location> GetEnCours();
    bool Modifier(Location location);
}
using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Services;

public interface ILocationService
{
    Location Louer(int idClient, int idVehicule, DateTime dateDebut, DateTime dateFinPrevue);
    Location Retourner(int idLocation, DateTime dateRetour);
    List<Location> GetEnCours();
    List<Location> GetHistoriqueByClient(int idClient);
    List<Location> GetHistoriqueByVehicule(int idVehicule);
    decimal GetChiffreAffairesTotal();
}
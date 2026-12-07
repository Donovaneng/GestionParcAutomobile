using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Services;

public interface ILocationService
{
    Location Louer(int idClient, int idVehicule, DateTime dateDebut, DateTime dateFinPrevue);
    ResultatRetourLocation Retourner(int idLocation, DateTime dateRetour);
    List<Location> GetEnCours();
    List<Location> GetHistoriqueByClient(int idClient);
    List<Location> GetHistoriqueByVehicule(int idVehicule);
    decimal GetChiffreAffairesTotal();
    decimal GetMontantPrevisionnelLocationsOuvertes();

    // Actualise le statut d'un véhicule selon ses locations.
    void ActualiserStatutVehicule(int idVehicule);
}
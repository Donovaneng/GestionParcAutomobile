using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Services;

public interface IStatistiquesService
{
    // ----- Véhicules -----
    List<StatVehicule> ChiffreAffairesParVehicule();
    List<StatVehicule> VehiculesLesPlusLoues(int top = 5);
    List<Vehicule> VehiculesSansLocation();
    List<Vehicule> VehiculesKilometrageEleve(int seuilKm);
    Dictionary<StatutVehicule, int> RepartitionParStatut();
    double TauxOccupation();
    decimal PrixMoyenParJour();

    // ----- Clients -----
    List<StatClient> MeilleursClients(int top = 5);

    // ----- Locations -----
    List<Location> LocationsEnRetard(DateTime? maintenant = null);
    double DureeMoyenneLocation();
    List<RevenuMensuel> RevenusParMois(int annee);

    // ----- Maintenance -----
    decimal CoutMaintenanceTotal();
    List<CoutMaintenanceVehicule> CoutMaintenanceParVehicule();

    // ----- Rentabilité -----
    List<BilanVehicule> BilanParVehicule();
}
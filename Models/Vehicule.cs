namespace GestionParcAutomobile.Models;

public class Vehicule
{
    public int Id { get; set; }
    public string Immatriculation { get; set; } = string.Empty;
    public string Marque { get; set; } = string.Empty;
    public string Modele { get; set; } = string.Empty;
    public int Annee { get; set; }
    public int Kilometrage { get; set; }
    public decimal PrixParJour { get; set; }
    public StatutVehicule Statut { get; set; } = StatutVehicule.Disponible;
}

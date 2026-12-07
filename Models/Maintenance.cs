namespace GestionParcAutomobile.Models;

public class Maintenance
{
    public int Id { get; set; }
    public int IdVehicule { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public DateTime? DateFin { get; set; }
    public decimal Cout { get; set; }
}

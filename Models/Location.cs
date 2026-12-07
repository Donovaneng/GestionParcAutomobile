namespace GestionParcAutomobile.Models;

public class Location
{
    public int Id { get; set; }
    public int IdVehicule { get; set; }
    public int IdClient { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFinPrevue { get; set; }
    public DateTime? DateRetour { get; set; }   // null tant que la location est en cours
    public decimal TarifJournalier { get; set; }
    public decimal MontantTotal { get; set; }
}


namespace GestionParcAutomobile.Exceptions;

// Signale qu'un véhicule recherché n'existe pas.
public class VehiculeIntrouvableException : Exception
{
    public VehiculeIntrouvableException(int id)
        : base($"Aucun véhicule avec l'identifiant {id} n'a été trouvé.")
    {
    }
}

namespace GestionParcAutomobile.Exceptions;

// Signale qu'une location recherchée n'existe pas.
public class LocationIntrouvableException : Exception
{
    public LocationIntrouvableException(int id)
        : base($"Aucune location avec l'identifiant {id} n'a été trouvée.")
    {
    }
}
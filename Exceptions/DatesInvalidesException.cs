namespace GestionParcAutomobile.Exceptions;

// Signale qu'une date ne respecte pas les règles de gestion.
public class DatesInvalidesException : Exception
{
    public DatesInvalidesException(string message)
        : base(message)
    {
    }
}
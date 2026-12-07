
namespace GestionParcAutomobile.Exceptions;

// Signale qu'un numéro de permis est déjà utilisé.
public class NumeroPermisDejaExistantException : Exception
{
    public NumeroPermisDejaExistantException(string numeroPermis)
        : base($"Un client possède déjà le numéro de permis « {numeroPermis} ».")
    {
    }
}


namespace GestionParcAutomobile.Exceptions;

// Signale qu'une immatriculation est déjà utilisée.
public class ImmatriculationDejaExistanteException : Exception
{
    public ImmatriculationDejaExistanteException(string immatriculation)
        : base($"Un véhicule avec l'immatriculation « {immatriculation} » existe déjà.")
    {
    }
}

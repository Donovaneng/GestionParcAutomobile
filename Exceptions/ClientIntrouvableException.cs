
namespace GestionParcAutomobile.Exceptions;

// Signale qu'un client recherché est introuvable.
public class ClientIntrouvableException : Exception
{
    public ClientIntrouvableException(int id)
        : base($"Aucun client avec l'identifiant {id} n'a été trouvé.")
    {
    }
}

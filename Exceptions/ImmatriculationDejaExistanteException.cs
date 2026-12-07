namespace GestionParcAutomobile.Exceptions;

public class ImmatriculationDejaExistanteException : Exception
{
    public ImmatriculationDejaExistanteException(string message) : base(message) { }
}
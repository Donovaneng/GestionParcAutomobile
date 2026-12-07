namespace GestionParcAutomobile.Exceptions;

public class VehiculeIndisponibleException : Exception
{
    public VehiculeIndisponibleException(string message) : base(message) { }
}
namespace GestionParcAutomobile.Exceptions;

// Signale qu'un véhicule ne peut pas être loué pendant la période demandée.
public class VehiculeIndisponibleException : Exception
{
    public VehiculeIndisponibleException(string message)
        : base(message)
    {
    }
}
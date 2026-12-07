using GestionParcAutomobile.Models;

namespace GestionParcAutomobile.Services;

public sealed class ResultatRetourLocation
{
    public Location Location { get; }
    public bool ConflitReservation { get; }
    public IReadOnlyList<Location> ReservationsEnConflit { get; }

    public ResultatRetourLocation(
        Location location,
        IReadOnlyList<Location> reservationsEnConflit)
    {
        Location = location ?? throw new ArgumentNullException(nameof(location));
        ReservationsEnConflit = reservationsEnConflit?.ToList()
            ?? throw new ArgumentNullException(nameof(reservationsEnConflit));
        ConflitReservation = ReservationsEnConflit.Count > 0;
    }
}

using Dsr.Architecture.Domain.Interfaces;
using WebApp.Domain.Enums;

namespace WebApp.Domain.Interfaces.Domain.Entities;

/// <summary>
/// Represents the reservation for a specific event.
/// </summary>
public interface IReservation : IEntity<Guid>
{
    /// <summary>
    /// Gets or sets the ID of the event.
    /// </summary>
    public Guid EventId { get; set; }

    /// <summary>
    /// Gets or sets the quantity of the reservation sites for the event.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the status of the reservation.
    /// </summary>
    public ReservationStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the expiration date of the reservation.
    /// </summary>
    public DateTime ExpirationDate { get; set; }

    /// <summary>
    /// Gets or sets the Event associated with this reservation.
    /// </summary>
    public IEvent? Event { get; set; }
}



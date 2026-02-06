using Dsr.Architecture.Domain.Entities;
using Dsr.Architecture.Utilities;
using WebApp.Domain.Enums;
using WebApp.Domain.Interfaces.Domain.Entities;

namespace WebApp.Domain.Entities;

/// <summary>
/// Represents the inventory level for a specific product.
/// </summary>
public class Reservation : Entity<Guid>, IReservation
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
    /// Gets or sets the product associated with this inventory item.
    /// </summary>
    public Event? Event { get; set; }

    /// <summary>
    /// Implementation of <see cref="IReservation.Event"/>
    /// </summary>
    IEvent? IReservation.Event { get => Event; set => Event = (Event?)value; }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="Reservation"/> class with default values.
    /// </summary>
    public Reservation() : base(Guid.NewGuid())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Reservation"/> class with a specified ID.
    /// </summary>
    /// <param name="id"></param>
    public Reservation(Guid? id) : base(id ?? Guid.NewGuid())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Reservation"/> class with default values.
    /// </summary>
    /// <param name="eventId"></param>
    /// <param name="quantity"></param>
    /// <param name="expirationDate"></param>
    /// <param name="id"></param>
    /// <param name="event"></param>
    public Reservation(Guid eventId, int quantity, DateTime expirationDate, Guid? id = null, Event? @event = null) : this(id)
        => (EventId, Quantity, Event, Status, ExpirationDate) 
            = (eventId, quantity, @event, ReservationStatus.Pending, expirationDate);

    /// <summary>
    /// Determines whether the reservation is pending.
    /// </summary>
    /// <returns>True if the reservation is pending; otherwise, false.</returns>
    public bool IsPending() => Status == ReservationStatus.Pending;
    /// <summary>
    /// Determines whether the reservation is expired.
    /// </summary>
    /// <returns>True if the reservation is expired; otherwise, false.</returns>
    public bool IsExpired() => DateTime.UtcNow > ExpirationDate;
    /// <summary>
    /// Determines whether the reservation is confirmed.
    /// </summary>
    /// <returns>True if the reservation is confirmed; otherwise, false.</returns>
    public bool IsConfirmed() => Status == ReservationStatus.Confirmed;
    /// <summary>
    /// Determines whether the reservation is cancelled.
    /// </summary>
    /// <returns>True if the reservation is cancelled; otherwise, false.</returns>
    public bool IsCancelled() => Status == ReservationStatus.Cancelled;
}

using Dsr.Architecture.Domain.Entities;
using WebApp.Domain.Enums;
using WebApp.Domain.Interfaces.Domain.Entities;

namespace WebApp.Domain.Entities;

/// <summary>
/// Represents a ticket in the event system.
/// </summary>
public class Ticket : Entity<Guid>, ITicket 
{
    /// <summary>
    /// Gets or sets the ID of the reservation associated with this ticket.
    /// </summary>
    public Guid ReservationId { get; set; }

    /// <summary>
    /// Gets or sets the unique code of the ticket.
    /// </summary>
    public Guid UniqueCode { get; set; }

    /// Gets or sets the status of the ticket.
    /// </summary>
    public TicketStatus Status { get; set; } 

    /// <summary>
    /// Gets or sets the product associated with this inventory item.
    /// </summary>
    public Reservation? Reservation { get; set; }

    /// <summary>
    /// Implementation of <see cref="IReservation.Event"/>
    /// </summary>
    IReservation? ITicket.Reservation { get => Reservation; set => Reservation = (Reservation?)value; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Ticket"/> class with default values.
    /// </summary>
    public Ticket() : base(Guid.NewGuid())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Ticket"/> class with a specified ID.
    /// </summary>
    /// <param name="id"></param>
    public Ticket(Guid? id) : base(id ?? Guid.NewGuid())
    {
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="Ticket"/> class with default values.
    /// </summary>
    /// <param name="reservationId"></param>
    /// <param name="uniqueCode"></param>
    /// <param name="id"></param>
    public Ticket(Guid reservationId, Guid uniqueCode, Guid? id = null) : this(id)
        => (ReservationId, UniqueCode, Status) = (reservationId, uniqueCode, TicketStatus.Valid);

    /// <summary>
    /// Determines whether the ticket is valid.
    /// </summary>
    /// <returns><c>true</c> if the ticket is valid; otherwise, <c>false</c>.</returns>
    public bool IsValid() => Status == TicketStatus.Valid;
    /// <summary>
    /// Determines whether the ticket is used.
    /// </summary>
    /// <returns><c>true</c> if the ticket is used; otherwise, <c>false</c>.</returns>
    public bool IsUsed() => Status == TicketStatus.Used;
    /// <summary>
    /// Determines whether the ticket is cancelled.
    /// </summary>
    /// <returns><c>true</c> if the ticket is cancelled; otherwise, <c>false</c>.</returns>
    public bool IsCancelled() => Status == TicketStatus.Cancelled;

}
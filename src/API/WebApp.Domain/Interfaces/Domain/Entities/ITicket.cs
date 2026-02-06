using Dsr.Architecture.Domain.Interfaces;
using WebApp.Domain.Enums;

namespace WebApp.Domain.Interfaces.Domain.Entities;

/// <summary>
/// Represents a ticket for an especific event.
/// </summary>
public interface ITicket : IEntity<Guid> 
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
    /// Gets or sets the Reservation associated with this ticket.
    /// </summary>
    public IReservation? Reservation { get; set; }
}


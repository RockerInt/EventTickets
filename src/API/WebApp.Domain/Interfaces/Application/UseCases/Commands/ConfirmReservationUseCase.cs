using Dsr.Architecture.Application.UseCases;
using Dsr.Architecture.Domain.Entities;
using WebApp.Domain.Entities;
using WebApp.Domain.Enums;

namespace WebApp.Domain.Interfaces.Application.UseCases.Commands;

/// <summary>
/// Represents the use case for confirming a reservation.
/// </summary>
public class ConfirmReservationUseCase(Guid reservationId) : UseCase<Result<List<Ticket>>>()
{
    /// <summary>
    /// Gets or sets the id of the reservation.
    /// </summary>
    public Guid ReservationId { get; set; } = reservationId;
}

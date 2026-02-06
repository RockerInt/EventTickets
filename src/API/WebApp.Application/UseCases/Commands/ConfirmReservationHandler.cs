using Dsr.Architecture.Domain.Entities;
using Dsr.Architecture.Utilities;
using MediatR;

using System.Collections.Generic;
using System.Threading;
using WebApp.Domain.Entities;
using WebApp.Domain.Enums;
using WebApp.Domain.Interfaces.Application.UseCases.Commands;
using WebApp.Domain.Interfaces.Domain.Entities;
using WebApp.Domain.Interfaces.Infrastructure;

namespace WebApp.Application.UseCases.Commands;

/// <summary>
/// Handles the confirmation of a reservation.
/// </summary>
public class ConfirmReservationHandle(IUnitOfWork unitOfWork)
    : IRequestHandler<ConfirmReservationUseCase, Result<List<Ticket>>>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    /// <summary>
    /// Handles the incoming request to confirm a reservation.
    /// </summary>
    /// <param name="request">The request containing reservation confirmation details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="Result{List{Ticket}}"/> containing the generated tickets or an error message.</returns>
    public async Task<Result<List<Ticket>>> Handle(ConfirmReservationUseCase request, CancellationToken cancellationToken)
    {
        if (request is null)
            return new Result<List<Ticket>>(null, 1, "Invalid request");
        // Search reservation by id      
        var result = await _unitOfWork.ReservationRepository.GetByIdAsync(request.ReservationId, cancellationToken);
        
        if (result?.Content is null)
            return new Result<List<Ticket>>(null, 1, "Reservation not found");
        else if (!string.IsNullOrWhiteSpace(result.ErrorMessage) || result.ResultCode != 0)
            return new Result<List<Ticket>>(null, result.ResultCode, result.ErrorMessage);

        var reservation = result.Content;
        reservation.Status = ReservationStatus.Confirmed;
        // Update reservation status to confirmed
        var updateResult = await _unitOfWork.ReservationRepository.UpdateAsync(reservation, cancellationToken);
        // Save changes in DB
        if (updateResult is not null && string.IsNullOrWhiteSpace(updateResult.ErrorMessage) && updateResult.ResultCode == 0)
            await _unitOfWork.CompleteAsync(cancellationToken);

        // Generate tickets for the reservation
        var tickets = new List<Ticket>();
        for(int i = 0; i < reservation.Quantity; i++)        
            tickets.Add(new() { ReservationId = reservation.Id, UniqueCode = Guid.NewGuid() });
        // add tickets
        var addResult = await _unitOfWork.TicketRepository.AddRangeAsync(tickets, cancellationToken);
        // Save changes in DB
        if (addResult is not null && string.IsNullOrWhiteSpace(addResult.ErrorMessage) && addResult.ResultCode == 0)
            await _unitOfWork.CompleteAsync(cancellationToken);

        return new Result<List<Ticket>>(tickets);
    }
}
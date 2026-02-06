using Dsr.Architecture.Domain.Entities;
using MediatR;

using WebApp.Domain.Entities;
using WebApp.Domain.Interfaces.Application.UseCases.Commands;
using WebApp.Domain.Interfaces.Infrastructure;

namespace WebApp.Application.UseCases.Commands;

/// <summary>
/// Handles the registration of a new reservation.
/// </summary>
public class RegisterReservationHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterReservationUseCase, ResultSimple>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    /// <summary>
    /// Handles the incoming request to register a new reservation.
    /// </summary>
    /// <param name="request">The request containing reservation registration details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="ResultSimple"/> indicating the outcome of the operation.</returns>
    public async Task<ResultSimple> Handle(RegisterReservationUseCase request, CancellationToken cancellationToken)
    {
        if (request?.Request is null)
            return new ResultSimple(1, "Invalid request");

        var result = await _unitOfWork.ReservationRepository.AddAsync(request.Request, cancellationToken);
        if (result != null && string.IsNullOrWhiteSpace(result.ErrorMessage) && result.ResultCode == 0)
            await _unitOfWork.CompleteAsync(cancellationToken);

        return new ResultSimple();
    }
}

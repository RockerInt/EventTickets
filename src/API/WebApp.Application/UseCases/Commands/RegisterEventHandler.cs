using Dsr.Architecture.Domain.Entities;
using MediatR;

using WebApp.Domain.Interfaces.Application.UseCases.Commands;
using WebApp.Domain.Interfaces.Infrastructure;

namespace WebApp.Application.UseCases.Commands;

/// <summary>
/// Handles the registration of a new event.
/// </summary>
public class RegisterEventHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterEventUseCase, ResultSimple>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    /// <summary>
    /// Handles the incoming request to register a new event.
    /// </summary>
    /// <param name="request">The request containing event registration details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="ResultSimple"/> indicating the outcome of the operation.</returns>
    public async Task<ResultSimple> Handle(RegisterEventUseCase request, CancellationToken cancellationToken)
    {
        if (request?.Request is null)
            return new ResultSimple(1, "Invalid request");

        var result = await _unitOfWork.EventRepository.AddAsync(request.Request, cancellationToken);
        if (result != null && string.IsNullOrWhiteSpace(result.ErrorMessage) && result.ResultCode == 0)
            await _unitOfWork.CompleteAsync(cancellationToken);

        return new ResultSimple();
    }
}

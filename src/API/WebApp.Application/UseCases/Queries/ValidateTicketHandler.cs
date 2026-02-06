using Dsr.Architecture.Domain.Entities;
using MediatR;
using WebApp.Domain.Entities;
using WebApp.Domain.Interfaces.Application.UseCases.Queries;
using WebApp.Domain.Interfaces.Infrastructure.Repositories;

namespace WebApp.Application.UseCases.Queries;

/// <summary>
/// Handles the retrieval of events data.
/// </summary>
public class ValidateTicketHandler(ITicketRepository ticketRepository)
    : IRequestHandler<ValidateTicketUseCase, ResultSimple>
{
    private readonly ITicketRepository _ticketRepository = ticketRepository;

    /// <summary>
    /// Handles the incoming request to validate a ticket.
    /// </summary>
    /// <param name="request">The request to validate a ticket.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="ResultSimple"/> indicating success or failure of the validation.</returns>
    public async Task<ResultSimple> Handle(ValidateTicketUseCase request, CancellationToken cancellationToken)
    {
        var result = await _ticketRepository.FirstAsync(x => x.UniqueCode == request.UniqueCode, cancellationToken);
        if (result is not null && !string.IsNullOrWhiteSpace(result.ErrorMessage))
            return new ResultSimple(result.ResultCode, result.ErrorMessage);

        if (result?.Content is null)
            return new ResultSimple(1, "Ticket not found");

        if (result.Content.IsUsed())
            return new ResultSimple(1, "Ticket already used");

        if (result.Content.IsCancelled())
            return new ResultSimple(1, "Ticket is cancelled");

        return new ResultSimple();
    }
}
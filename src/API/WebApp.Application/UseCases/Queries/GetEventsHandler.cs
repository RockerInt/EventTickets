using Dsr.Architecture.Domain.Entities;
using MediatR;
using WebApp.Domain.Entities;
using WebApp.Domain.Interfaces.Application.UseCases.Queries;
using WebApp.Domain.Interfaces.Infrastructure.Repositories;

namespace WebApp.Application.UseCases.Queries;

/// <summary>
/// Handles the retrieval of events data.
/// </summary>
public class GetEventsHandler(IEventRepository eventRepository)
    : IRequestHandler<GetEventsUseCase, Result<List<Event>>>
{
    private readonly IEventRepository _eventRepository = eventRepository;

    /// <summary>
    /// Handles the incoming request to get all events.
    /// </summary>
    /// <param name="request">The request to get events.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="Result{T}"/> containing a list of events or an error message.</returns>
    public async Task<Result<List<Event>>> Handle(GetEventsUseCase request, CancellationToken cancellationToken)
    {
        List<Event> events = [];

        var result = await _eventRepository.GetAllAsync(cancellationToken);
            if (result != null && result.Content != null)
                events = [.. result.Content];        

        if (events is not null && events.Count > 0)
            return new Result<List<Event>>(events);
        else
            return new Result<List<Event>>([], 1, "No events found.");

    }
}
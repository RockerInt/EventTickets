using Dsr.Architecture.Infrastructure.Persistence;
using Dsr.Architecture.Utilities.TryCatch;
using Microsoft.Extensions.Logging;
using WebApp.Domain.Interfaces.Infrastructure;
using WebApp.Domain.Interfaces.Infrastructure.Repositories;

namespace WebApp.Infrastructure;

/// <summary>
/// Unit of Work implementation for managing multiple repositories in SqlLite.
/// This class encapsulates the repositories for client, product, inventory, sale, and sale item data.
/// </summary>
/// <param name="dbContext"></param>
/// <param name="eventRepository"></param>
/// <param name="reservationRepository"></param>
/// <param name="ticketRepository"></param>
/// <param name="logger"></param>
public class UnitOfWork(
    AppDbContext dbContext,
    IEventRepository eventRepository,
    IReservationRepository reservationRepository,
    ITicketRepository ticketRepository,
    ILogger<UnitOfWork> logger) : UnitOfWorkBase(dbContext), IUnitOfWork
{

    private readonly ILogger<UnitOfWork> _logger = logger;
    public IEventRepository EventRepository { get; } = eventRepository;
    public IReservationRepository ReservationRepository { get; } = reservationRepository;
    public ITicketRepository TicketRepository { get; } = ticketRepository;

    /// <summary>
    /// Completes the unit of work by saving changes to the database.
    /// This method is wrapped in a try-catch block to handle any exceptions that may occur
    /// during the save operation. If an error occurs, it logs the error and rethrows it for further handling.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public new Task<int> CompleteAsync(CancellationToken cancellationToken = default)
        => this.Try(async () => await base.CompleteAsync(cancellationToken))
        .Catch((error) =>
        {
            _logger.LogError(error, "An error occurred while completing the unit of work.");
            throw error;
        })
        .Apply();
}
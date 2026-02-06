using WebApp.Domain.Interfaces.Infrastructure.Repositories;

namespace WebApp.Domain.Interfaces.Infrastructure;

/// <summary>
/// Represents a repository for managing client data.
/// </summary>
public interface IUnitOfWork : Dsr.Architecture.Infrastructure.Persistence.Interfaces.IUnitOfWork
{
    IEventRepository EventRepository { get; }
    IReservationRepository ReservationRepository { get; }
    ITicketRepository TicketRepository { get; }
}


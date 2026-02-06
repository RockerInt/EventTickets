using Dsr.Architecture.Infrastructure.Persistence.EntityFramework;
using Microsoft.Extensions.Logging;
using WebApp.Domain.Entities;
using WebApp.Domain.Interfaces.Infrastructure.Repositories;

namespace WebApp.Infrastructure.Repositories;

/// <summary>
/// Implements the <see cref="ITicketRepository"/> interface for managing ticket data in SqlLite.
/// </summary>
public class TicketRepository(AppDbContext dbContext, ILogger<TicketRepository> logger)
     : EntityFrameworkRepository<Guid, Ticket>(dbContext, logger), ITicketRepository
{
}

using Dsr.Architecture.Infrastructure.Persistence.EntityFramework;
using Microsoft.Extensions.Logging;
using WebApp.Domain.Entities;
using WebApp.Domain.Interfaces.Infrastructure.Repositories;

namespace WebApp.Infrastructure.Repositories;

/// <summary>
/// Implements the <see cref="IEventRepository"/> interface for managing event data in SqlLite.
/// </summary>
public class EventRepository(AppDbContext dbContext, ILogger<EventRepository> logger)
    : EntityFrameworkRepository<Guid, Event>(dbContext, logger), IEventRepository
{
}


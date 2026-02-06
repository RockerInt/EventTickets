using Dsr.Architecture.Infrastructure.Persistence.EntityFramework;
using Microsoft.Extensions.Logging;
using WebApp.Domain.Entities;
using WebApp.Domain.Interfaces.Infrastructure.Repositories;

namespace WebApp.Infrastructure.Repositories;

/// <summary>
/// Implements the <see cref="IReservationRepository"/> interface for managing reservation data in SqlLite.
/// </summary>
public class ReservationRepository(AppDbContext dbContext, ILogger<ReservationRepository> logger)
    : EntityFrameworkRepository<Guid, Reservation>(dbContext, logger), IReservationRepository
{
}



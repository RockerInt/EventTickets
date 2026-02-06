using Dsr.Architecture.Infrastructure.Persistence.Interfaces;
using WebApp.Domain.Entities;

namespace WebApp.Domain.Interfaces.Infrastructure.Repositories;

/// <summary>
/// Represents a repository for managing reservation data.
/// </summary>
public interface IReservationRepository: IRepository<Guid, Reservation>
{
}



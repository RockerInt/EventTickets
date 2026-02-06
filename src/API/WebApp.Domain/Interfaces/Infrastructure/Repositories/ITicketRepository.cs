using Dsr.Architecture.Infrastructure.Persistence.Interfaces;
using WebApp.Domain.Entities; 

namespace WebApp.Domain.Interfaces.Infrastructure.Repositories;

/// <summary>
/// Represents a repository for managing ticket data.
/// </summary> 
public interface ITicketRepository : IRepository<Guid, Ticket>
{
}
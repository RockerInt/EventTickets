using Dsr.Architecture.Application.UseCases;
using Dsr.Architecture.Domain.Entities;
using WebApp.Domain.Entities;
using WebApp.Domain.Interfaces.Domain.Entities;

namespace WebApp.Domain.Interfaces.Application.UseCases.Queries;

/// <summary>
/// Represents the use case for validating a ticket.
/// </summary>
public class ValidateTicketUseCase(Guid uniqueCode) : UseCase<ResultSimple>()
{
    /// <summary>
    /// Gets or sets the unique code of the ticket.
    /// </summary>
    public Guid UniqueCode { get; set; } = uniqueCode;
}

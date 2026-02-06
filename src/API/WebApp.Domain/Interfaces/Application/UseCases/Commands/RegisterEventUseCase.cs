using Dsr.Architecture.Application.UseCases;
using Dsr.Architecture.Domain.Entities;
using WebApp.Domain.Entities;

namespace WebApp.Domain.Interfaces.Application.UseCases.Commands;

/// <summary>
/// Represents the use case for registering a new event.
/// </summary>
public class RegisterEventUseCase(Event? request) : UseCase<Event, ResultSimple>(request)
{
}

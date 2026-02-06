using Dsr.Architecture.Application.UseCases;
using Dsr.Architecture.Domain.Entities;
using WebApp.Domain.Entities;
using WebApp.Domain.Enums;

namespace WebApp.Domain.Interfaces.Application.UseCases.Commands;

/// <summary>
/// Represents the use case for registering a new reservation.
/// </summary>
public class RegisterReservationUseCase(Reservation? request) : UseCase<Reservation, ResultSimple>(request)
{
}

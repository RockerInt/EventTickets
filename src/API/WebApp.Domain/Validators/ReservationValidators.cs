using FluentValidation;
using WebApp.Domain.Interfaces.Application.UseCases.Commands;

namespace WebApp.Domain.Validators;

public class RegisterReservationValidator : AbstractValidator<RegisterReservationUseCase>
{
    public RegisterReservationValidator()
    {
        RuleFor(x => x.Request)
            .NotNull()
            .WithMessage("Reservation cannot be null.");

        RuleFor(x => x.Request!.EventId)
            .IsGuid()
            .WithMessage("Event ID is required.");        

        RuleFor(x => x.Request!.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");
        
        RuleFor(x => x.Request!.ExpirationDate)
            .NotNull()
            .WithMessage("Expiration date is required.")
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Expiration date must be in the future.");
    }
}

public class ConfirmReservationValidator : AbstractValidator<ConfirmReservationUseCase>
{
    public ConfirmReservationValidator()
    {
        RuleFor(x => x.ReservationId)
            .IsGuid()
            .WithMessage("Reservation ID is required.");
    }
}
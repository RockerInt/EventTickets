using FluentValidation;
using WebApp.Domain.Interfaces.Application.UseCases.Commands;

namespace WebApp.Domain.Validators;

public class RegisterEventValidator : AbstractValidator<RegisterEventUseCase>
{
    public RegisterEventValidator()
    {
        RuleFor(x => x.Request)
            .NotNull()
            .WithMessage("Event cannot be null.");

        RuleFor(x => x.Request!.Name)
            .NotEmpty()
            .WithMessage("Event name is required.");

        RuleFor(x => x.Request!.TotalCapacity)
            .GreaterThan(0)
            .WithMessage("Total capacity must be greater than zero.");

        RuleFor(x => x.Request!.AvailableCapacity)
            .GreaterThan(0)
            .WithMessage("Available capacity must be greater than zero.");
    }
}
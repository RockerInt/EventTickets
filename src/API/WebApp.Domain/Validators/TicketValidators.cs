using FluentValidation;
using WebApp.Domain.Interfaces.Application.UseCases.Queries;

namespace WebApp.Domain.Validators;

public class ValidateTicketValidator : AbstractValidator<ValidateTicketUseCase>
{
    public ValidateTicketValidator()
    {
        RuleFor(x => x.UniqueCode)
            .IsGuid()
            .WithMessage("Ticket unique code is required.");
    }
}
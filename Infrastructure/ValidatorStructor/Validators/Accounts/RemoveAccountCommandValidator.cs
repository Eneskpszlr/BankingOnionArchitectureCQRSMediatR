using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Accounts;

namespace Project.ValidatorStructor.Validators.Accounts
{
    public class RemoveAccountCommandValidator : AbstractValidator<RemoveAccountCommand>
    {
        public RemoveAccountCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz hesap Id.");
        }
    }
}

using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Accounts;

namespace Project.ValidatorStructor.Validators.Accounts
{
    public class UpdateAccountCommandValidator : AbstractValidator<UpdateAccountCommand>
    {
        public UpdateAccountCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz hesap Id.");

            RuleFor(x => x.AccountNumber)
                .NotEmpty().MaximumLength(20);

            RuleFor(x => x.Balance)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.BranchId)
                .GreaterThan(0);

            RuleFor(x => x.CustomerId)
                .GreaterThan(0);
        }
    }
}

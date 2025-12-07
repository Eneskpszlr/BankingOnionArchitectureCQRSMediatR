using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Customers;

namespace Project.ValidatorStructor.Validators.Customers
{
    public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
    {
        public UpdateCustomerCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id bilgisi geçersiz.");

            RuleFor(x => x.FirstName)
                .NotEmpty().MaximumLength(50);

            RuleFor(x => x.LastName)
                .NotEmpty().MaximumLength(50);

            RuleFor(x => x.IdentityNumber)
                .NotEmpty().Length(11);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Phone)
                .NotEmpty()
                .Matches("^[0-9]{10,11}$");

            RuleFor(x => x.Address)
                .NotEmpty();
        }
    }
}

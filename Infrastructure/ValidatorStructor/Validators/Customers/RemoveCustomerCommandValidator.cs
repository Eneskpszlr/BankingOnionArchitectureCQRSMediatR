using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Customers;

namespace Project.ValidatorStructor.Validators.Customers
{
    public class RemoveCustomerCommandValidator : AbstractValidator<RemoveCustomerCommand>
    {
        public RemoveCustomerCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Silme işlemi için Id belirtilmelidir.");
        }
    }
}

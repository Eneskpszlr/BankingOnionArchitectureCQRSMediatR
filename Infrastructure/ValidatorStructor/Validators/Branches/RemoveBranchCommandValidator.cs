using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Branches;

namespace Project.ValidatorStructor.Validators.Branches
{
    public class RemoveBranchCommandValidator : AbstractValidator<RemoveBranchCommand>
    {
        public RemoveBranchCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz şube Id.");
        }
    }
}

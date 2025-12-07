using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Branches;

namespace Project.ValidatorStructor.Validators.Branches
{
    public class UpdateBranchCommandValidator : AbstractValidator<UpdateBranchCommand>
    {
        public UpdateBranchCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz şube Id.");

            RuleFor(x => x.BranchName)
                .NotEmpty().MaximumLength(50);

            RuleFor(x => x.Address)
                .NotEmpty();
        }
    }
}

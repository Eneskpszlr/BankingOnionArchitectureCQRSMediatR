using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Branches;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.ValidatorStructor.Validators.Branches
{
    public class CreateBranchCommandValidator : AbstractValidator<CreateBranchCommand>
    {
        public CreateBranchCommandValidator()
        {
            RuleFor(x => x.BranchName)
                .NotEmpty().WithMessage("Şube adı boş olamaz.")
                .MaximumLength(50).WithMessage("Şube adı 50 karakterden uzun olamaz.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Adres boş olamaz.");
        }
    }
}

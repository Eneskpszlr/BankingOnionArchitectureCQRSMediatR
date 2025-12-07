using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Accounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.ValidatorStructor.Validators.Accounts
{
    public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
    {
        public CreateAccountCommandValidator()
        {
            RuleFor(x => x.AccountNumber)
                .NotEmpty().WithMessage("Hesap numarası boş olamaz.")
                .MaximumLength(20).WithMessage("Hesap numarası en fazla 20 karakter olabilir.");

            RuleFor(x => x.Balance)
                .GreaterThanOrEqualTo(0).WithMessage("Başlangıç bakiyesi negatif olamaz.");

            RuleFor(x => x.BranchId)
                .GreaterThan(0).WithMessage("Geçerli bir şube Id girilmelidir.");

            RuleFor(x => x.CustomerId)
                .GreaterThan(0).WithMessage("Geçerli bir müşteri Id girilmelidir.");
        }
    }
}

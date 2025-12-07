using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.ValidatorStructor.Validators.Transactions
{
    public class DepositTransactionCommandValidator : AbstractValidator<DepositTransactionCommand>
    {
        public DepositTransactionCommandValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Yatırılacak tutar sıfırdan büyük olmalıdır.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama boş olamaz.")
                .MaximumLength(200).WithMessage("Açıklama 200 karakterden uzun olamaz.");

            RuleFor(x => x.AccountId)
                .GreaterThan(0).WithMessage("Geçersiz hesap Id.");
        }
    }
}

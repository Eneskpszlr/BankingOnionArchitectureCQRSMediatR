using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Transactions;

namespace Project.ValidatorStructor.Validators.Transactions
{
    public class WithdrawTransactionCommandValidator : AbstractValidator<WithdrawTransactionCommand>
    {
        public WithdrawTransactionCommandValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Çekilecek tutar sıfırdan büyük olmalıdır.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama boş olamaz.")
                .MaximumLength(200);

            RuleFor(x => x.AccountId)
                .GreaterThan(0).WithMessage("Geçersiz hesap Id.");
        }
    }
}

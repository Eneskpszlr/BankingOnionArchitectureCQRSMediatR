using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Transactions;

namespace Project.ValidatorStructor.Validators.Transactions
{
    public class TransferTransactionCommandValidator : AbstractValidator<TransferTransactionCommand>
    {
        public TransferTransactionCommandValidator()
        {
            RuleFor(x => x.FromAccountId)
                .GreaterThan(0).WithMessage("Gönderen hesap Id geçersiz.");

            RuleFor(x => x.ToAccountId)
                .GreaterThan(0).WithMessage("Alıcı hesap Id geçersiz.");

            RuleFor(x => x.FromAccountId)
                .NotEqual(x => x.ToAccountId)
                .WithMessage("Gönderen ve alıcı hesap aynı olamaz.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Transfer miktarı sıfırdan büyük olmalıdır.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama boş olamaz.")
                .MaximumLength(200);
        }
    }
}

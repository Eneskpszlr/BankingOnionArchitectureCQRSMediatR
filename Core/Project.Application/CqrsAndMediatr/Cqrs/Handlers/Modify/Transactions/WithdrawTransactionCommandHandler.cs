using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Transactions;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Transactions;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;
using Project.Domain.Enums;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Transactions
{
    public class WithdrawTransactionCommandHandler : IRequestHandler<WithdrawTransactionCommand, WithdrawTransactionCommandResult>
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAccountRepository _accountRepository;

        public WithdrawTransactionCommandHandler(
            ITransactionRepository transactionRepository,
            IAccountRepository accountRepository)
        {
            _transactionRepository = transactionRepository;
            _accountRepository = accountRepository;
        }

        public async Task<WithdrawTransactionCommandResult> Handle(WithdrawTransactionCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByIdAsync(request.AccountId);
            if (account == null)
                throw new NotFoundException("Hesap bulunamadı.");

            if (account.Balance < request.Amount)
                throw new BusinessException("Hesap bakiyesi yetersiz.");

            account.Balance -= request.Amount;
            account.UpdatedDate = DateTime.Now;
            account.Status = DataStatus.Updated;

            var transaction = new Transaction
            {
                AccountId = request.AccountId,
                Amount = request.Amount,
                Type = TransactionType.Withdraw,
                Description = request.Description,
                CreatedDate = DateTime.Now,
                Status = DataStatus.Inserted
            };

            await _transactionRepository.CreateAsync(transaction);
            await _accountRepository.SaveChangesAsync();

            return new WithdrawTransactionCommandResult { EntityId = transaction.Id };
        }
    }

}

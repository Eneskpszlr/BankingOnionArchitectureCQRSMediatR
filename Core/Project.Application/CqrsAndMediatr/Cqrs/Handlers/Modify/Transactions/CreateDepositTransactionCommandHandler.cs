using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Transactions;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Transactions;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;
using Project.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Transactions
{
    public class DepositTransactionCommandHandler : IRequestHandler<DepositTransactionCommand, DepositTransactionCommandResult>
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAccountRepository _accountRepository;

        public DepositTransactionCommandHandler(
            ITransactionRepository transactionRepository,
            IAccountRepository accountRepository)
        {
            _transactionRepository = transactionRepository;
            _accountRepository = accountRepository;
        }

        public async Task<DepositTransactionCommandResult> Handle(DepositTransactionCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByIdAsync(request.AccountId);
            if (account == null)
                throw new NotFoundException("Hesap bulunamadı.");

            account.Balance += request.Amount;
            account.UpdatedDate = DateTime.Now;
            account.Status = DataStatus.Updated;

            var transaction = new Transaction
            {
                AccountId = request.AccountId,
                Amount = request.Amount,
                Type = TransactionType.Deposit,
                Description = request.Description,
                CreatedDate = DateTime.Now,
                Status = DataStatus.Inserted
            };

            await _transactionRepository.CreateAsync(transaction);
            await _accountRepository.SaveChangesAsync();

            return new DepositTransactionCommandResult { EntityId = transaction.Id };
        }
    }
}

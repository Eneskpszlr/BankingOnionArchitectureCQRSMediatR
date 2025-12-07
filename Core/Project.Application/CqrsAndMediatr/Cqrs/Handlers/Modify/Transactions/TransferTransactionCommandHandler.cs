using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Transactions;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Transactions;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;
using Project.Domain.Enums;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Transactions
{
    public class TransferTransactionCommandHandler : IRequestHandler<TransferTransactionCommand, TransferTransactionCommandResult>
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAccountRepository _accountRepository;

        public TransferTransactionCommandHandler(
            ITransactionRepository transactionRepository,
            IAccountRepository accountRepository)
        {
            _transactionRepository = transactionRepository;
            _accountRepository = accountRepository;
        }

        public async Task<TransferTransactionCommandResult> Handle(TransferTransactionCommand request, CancellationToken cancellationToken)
        {
            var sender = await _accountRepository.GetByIdAsync(request.FromAccountId);
            if (sender == null)
                throw new NotFoundException("Gönderen hesap bulunamadı.");

            var receiver = await _accountRepository.GetByIdAsync(request.ToAccountId);
            if (receiver == null)
                throw new NotFoundException("Alıcı hesap bulunamadı.");

            if (sender.Balance < request.Amount)
                throw new BusinessException("Gönderen hesap bakiyesi yetersiz.");

            sender.Balance -= request.Amount;
            receiver.Balance += request.Amount;

            sender.UpdatedDate = DateTime.Now;
            receiver.UpdatedDate = DateTime.Now;

            var transaction = new Transaction
            {
                AccountId = request.FromAccountId,
                TargetAccountId = request.ToAccountId,
                Amount = request.Amount,
                Type = TransactionType.Transfer,
                Description = request.Description,
                CreatedDate = DateTime.Now,
                Status = DataStatus.Inserted
            };

            await _transactionRepository.CreateAsync(transaction);
            await _accountRepository.SaveChangesAsync();

            return new TransferTransactionCommandResult { EntityId = transaction.Id };
        }
    }

}

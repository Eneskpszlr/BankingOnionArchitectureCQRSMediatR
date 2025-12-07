using AutoMapper;
using Project.Application.DTOClasses;
using Project.Application.Exceptions;
using Project.Application.ManagerInterfaces;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;
using Project.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.InnerInfrastructure.ManagerConcretes
{
    public class TransactionManager : BaseManager<TransactionDto, Transaction>, ITransactionManager
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAccountRepository _accountRepository;

        public TransactionManager(ITransactionRepository transactionRepository,IAccountRepository accountRepository,IMapper mapper)
            : base(transactionRepository, mapper)
        {
            _transactionRepository = transactionRepository;
            _accountRepository = accountRepository;
        }

        #region Deposit

        public async Task<TransactionDto> DepositAsync(DepositDto dto)
        {
            if (dto.Amount <= 0)
                throw new BusinessException("Yatırılacak tutar 0 veya negatif olamaz.");

            var account = await _accountRepository.GetByIdAsync(dto.AccountId);
            if (account == null)
                throw new NotFoundException("Hesap bulunamadı.");

            account.Balance += dto.Amount;

            var transaction = new Transaction
            {
                AccountId = dto.AccountId,
                Amount = dto.Amount,
                Description = dto.Description ?? "Para yatırma işlemi",
                Type = TransactionType.Deposit,
                CreatedDate = DateTime.Now,
                Status = DataStatus.Inserted
            };

            await _transactionRepository.CreateAsync(transaction);
            return _mapper.Map<TransactionDto>(transaction);
        }

        #endregion

        #region Withdraw

        public async Task<TransactionDto> WithdrawAsync(WithdrawDto dto)
        {
            if (dto.Amount <= 0)
                throw new BusinessException("Çekilecek tutar 0 veya negatif olamaz.");

            var account = await _accountRepository.GetByIdAsync(dto.AccountId);
            if (account == null)
                throw new NotFoundException("Hesap bulunamadı.");

            if (account.Balance < dto.Amount)
                throw new BusinessException("Hesap bakiyesi yetersiz.");

            account.Balance -= dto.Amount;

            var transaction = new Transaction
            {
                AccountId = dto.AccountId,
                Amount = dto.Amount,
                Description = dto.Description ?? "Para çekme işlemi",
                Type = TransactionType.Withdraw,
                CreatedDate = DateTime.Now,
                Status = DataStatus.Inserted
            };

            await _transactionRepository.CreateAsync(transaction);
            return _mapper.Map<TransactionDto>(transaction);
        }

        #endregion

        #region Transfer

        public async Task<TransactionDto> TransferAsync(TransferDto dto)
        {
            if (dto.Amount <= 0)
                throw new BusinessException("Transfer tutarı 0 veya negatif olamaz.");

            if (dto.FromAccountId == dto.ToAccountId)
                throw new BusinessException("Gönderen ve alıcı hesap aynı olamaz.");

            var fromAccount = await _accountRepository.GetByIdAsync(dto.FromAccountId);
            if (fromAccount == null)
                throw new NotFoundException("Gönderen hesap bulunamadı.");

            var toAccount = await _accountRepository.GetByIdAsync(dto.ToAccountId);
            if (toAccount == null)
                throw new NotFoundException("Alıcı hesap bulunamadı.");

            if (fromAccount.Balance < dto.Amount)
                throw new BusinessException("Gönderen hesabın bakiyesi yetersiz.");

            fromAccount.Balance -= dto.Amount;
            toAccount.Balance += dto.Amount;

            // Gönderen transaction kaydı
            var senderTransaction = new Transaction
            {
                AccountId = dto.FromAccountId,
                Amount = dto.Amount,
                Description = dto.Description ?? $"Hesap {dto.ToAccountId} numaralı hesaba transfer",
                Type = TransactionType.Transfer,
                CreatedDate = DateTime.Now,
                Status = DataStatus.Inserted
            };

            // Alıcı transaction kaydı
            var receiverTransaction = new Transaction
            {
                AccountId = dto.ToAccountId,
                Amount = dto.Amount,
                Description = dto.Description ?? $"Hesap {dto.FromAccountId} numaralı hesaptan gelen transfer",
                Type = TransactionType.TransferReceived,
                CreatedDate = DateTime.Now,
                Status = DataStatus.Inserted
            };

            await _transactionRepository.CreateAsync(senderTransaction);
            await _transactionRepository.CreateAsync(receiverTransaction);

            return _mapper.Map<TransactionDto>(senderTransaction);
        }

        #endregion

        #region Queries

        public async Task<List<TransactionDto>> GetByAccountIdAsync(int accountId)
        {
            var transactions = _transactionRepository
                .Where(x => x.AccountId == accountId)
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            return _mapper.Map<List<TransactionDto>>(transactions);
        }

        #endregion
    }
}

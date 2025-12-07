using Project.Application.DTOClasses;
using Project.Domain.Entities;

namespace Project.Application.ManagerInterfaces
{
    public interface ITransactionManager : IManager<TransactionDto, Transaction>
    {
        Task<TransactionDto> DepositAsync(DepositDto dto);
        Task<TransactionDto> WithdrawAsync(WithdrawDto dto);
        Task<TransactionDto> TransferAsync(TransferDto dto);

        Task<List<TransactionDto>> GetByAccountIdAsync(int accountId);
    }
}

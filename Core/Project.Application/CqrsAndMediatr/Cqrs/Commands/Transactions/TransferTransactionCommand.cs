using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Transactions;

namespace Project.Application.CqrsAndMediatr.Cqrs.Commands.Transactions
{
    public class TransferTransactionCommand : IRequest<TransferTransactionCommandResult>
    {
        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

}

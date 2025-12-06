using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Transactions;

namespace Project.Application.CqrsAndMediatr.Cqrs.Commands.Transactions
{
    public class WithdrawTransactionCommand : IRequest<WithdrawTransactionCommandResult>
    {
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

}

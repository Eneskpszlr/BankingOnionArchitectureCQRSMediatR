using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Accounts;

namespace Project.Application.CqrsAndMediatr.Cqrs.Commands.Accounts
{
    public class UpdateAccountCommand : IRequest<UpdateAccountCommandResult>
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public int BranchId { get; set; }
        public int CustomerId { get; set; }
    }
}

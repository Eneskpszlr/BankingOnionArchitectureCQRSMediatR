using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Accounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Commands.Accounts
{
    public class CreateAccountCommand : IRequest<CreateAccountCommandResult>
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public int BranchId { get; set; }
        public int CustomerId { get; set; }
    }
}

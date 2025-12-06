using Project.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Transactions
{
    public class GetTransactionQueryResult
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public TransactionType TransactionType { get; set; }

        public int? TargetAccountId { get; set; }
        public int AccountId { get; set; }
    }
}

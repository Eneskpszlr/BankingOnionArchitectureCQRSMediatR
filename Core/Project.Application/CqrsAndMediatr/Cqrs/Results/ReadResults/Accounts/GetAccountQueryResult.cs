using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Accounts
{
    public class GetAccountQueryResult
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public int BranchId { get; set; }
        public int CustomerId { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.PresentationContract.ResponseModels.Accounts
{
    public class AccountResponse
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }

        public int BranchId { get; set; }
        public string BranchName { get; set; }

        public int CustomerId { get; set; }
        public string CustomerFullName { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}

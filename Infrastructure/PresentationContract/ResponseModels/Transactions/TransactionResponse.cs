using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.PresentationContract.ResponseModels.Transactions
{
    public class TransactionResponse
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }

        public string Description { get; set; }
        public string TransactionType { get; set; }

        public int AccountId { get; set; }
        public string AccountNumber { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}

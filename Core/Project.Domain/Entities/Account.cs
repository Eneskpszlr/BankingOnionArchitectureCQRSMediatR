namespace Project.Domain.Entities
{
    public class Account : BaseEntity
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }

        // Relations
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public int BranchId { get; set; }
        public Branch Branch { get; set; }

        // Navigation
        public List<Transaction> Transactions { get; set; } = new();
    }
}

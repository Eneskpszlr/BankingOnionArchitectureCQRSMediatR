namespace Project.Domain.Entities
{
    public class Account : BaseEntity
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }

        // Relations
        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; }
        public int BranchId { get; set; }
        public virtual Branch Branch { get; set; }

        // Navigation
        public virtual List<Transaction> Transactions { get; set; }
    }
}

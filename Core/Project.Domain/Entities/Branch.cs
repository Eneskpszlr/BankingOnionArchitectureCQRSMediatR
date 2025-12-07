namespace Project.Domain.Entities
{
    public class Branch : BaseEntity
    {
        public string BranchName { get; set; }
        public string Address { get; set; }

        // Navigation
        public virtual List<Customer> Customers { get; set; }
        public virtual List<Account> Accounts { get; set; }
    }
}

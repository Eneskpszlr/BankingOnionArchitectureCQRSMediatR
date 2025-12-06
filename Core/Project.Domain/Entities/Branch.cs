namespace Project.Domain.Entities
{
    public class Branch : BaseEntity
    {
        public string BranchName { get; set; }
        public string Address { get; set; }

        // Navigation
        public List<Customer> Customers { get; set; } = new();
    }
}

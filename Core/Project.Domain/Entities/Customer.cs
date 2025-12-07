namespace Project.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string IdentityNumber { get; set; }

        // Relation
        public int BranchId { get; set; }
        public virtual Branch Branch { get; set; }

        // Navigation
        public virtual List<Account> Accounts { get; set; } = new();
    }
}

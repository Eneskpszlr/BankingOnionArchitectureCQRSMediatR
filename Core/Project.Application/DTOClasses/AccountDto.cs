namespace Project.Application.DTOClasses
{
    public class AccountDto : BaseDto
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public int CustomerId { get; set; }
        public int BranchId { get; set; }
    }
}

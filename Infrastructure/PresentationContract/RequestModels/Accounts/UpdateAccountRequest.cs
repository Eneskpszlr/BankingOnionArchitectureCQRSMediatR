namespace Project.PresentationContract.RequestModels.Accounts
{
    public class UpdateAccountRequest
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public int BranchId { get; set; }
        public int CustomerId { get; set; }
    }
}

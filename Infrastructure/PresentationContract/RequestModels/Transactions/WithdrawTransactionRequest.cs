namespace Project.PresentationContract.RequestModels.Transactions
{
    public class WithdrawTransactionRequest
    {
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public int AccountId { get; set; }
    }
}

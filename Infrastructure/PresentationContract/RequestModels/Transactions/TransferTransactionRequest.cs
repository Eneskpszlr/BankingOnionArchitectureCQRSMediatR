namespace Project.PresentationContract.RequestModels.Transactions
{
    public class TransferTransactionRequest
    {
        public decimal Amount { get; set; }
        public string Description { get; set; }

        public int SourceAccountId { get; set; }
        public int TargetAccountId { get; set; }
    }
}

namespace Project.PresentationContract.RequestModels.Branches
{
    public class UpdateBranchRequest
    {
        public int Id { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }
    }
}

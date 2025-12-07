using Project.Domain.Enums;

namespace Project.Application.DTOClasses
{
    public class TransactionDto : BaseDto
    {
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public TransactionType TransactionType { get; set; }
        public int AccountId { get; set; }
    }
}

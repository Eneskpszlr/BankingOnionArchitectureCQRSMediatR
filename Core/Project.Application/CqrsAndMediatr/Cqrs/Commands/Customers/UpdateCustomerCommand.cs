using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Customers;

namespace Project.Application.CqrsAndMediatr.Cqrs.Commands.Customers
{
    public class UpdateCustomerCommand : IRequest<UpdateCustomerCommandResult>
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IdentityNumber { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }

}

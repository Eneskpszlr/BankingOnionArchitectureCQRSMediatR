using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Customers;

namespace Project.Application.CqrsAndMediatr.Cqrs.Commands.Customers
{
    public class RemoveCustomerCommand : IRequest<RemoveCustomerCommandResult>
    {
        public RemoveCustomerCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }

}

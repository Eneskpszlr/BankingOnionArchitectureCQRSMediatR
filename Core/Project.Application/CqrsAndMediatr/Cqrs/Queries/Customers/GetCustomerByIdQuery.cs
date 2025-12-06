using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Customers;

namespace Project.Application.CqrsAndMediatr.Cqrs.Queries.Customers
{
    public class GetCustomerByIdQuery : IRequest<GetCustomerByIdQueryResult>
    {
        public GetCustomerByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}

using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Transactions;

namespace Project.Application.CqrsAndMediatr.Cqrs.Queries.Transactions
{
    public class GetTransactionByIdQuery : IRequest<GetTransactionByIdQueryResult>
    {
        public GetTransactionByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}

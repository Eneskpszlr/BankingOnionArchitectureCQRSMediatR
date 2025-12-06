using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Accounts;

namespace Project.Application.CqrsAndMediatr.Cqrs.Queries.Accounts
{
    public class GetAccountByIdQuery : IRequest<GetAccountByIdQueryResult>
    {
        public GetAccountByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}

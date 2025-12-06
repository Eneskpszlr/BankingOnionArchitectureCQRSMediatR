using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Branches;

namespace Project.Application.CqrsAndMediatr.Cqrs.Queries.Branches
{
    public class GetBranchByIdQuery : IRequest<GetBranchByIdQueryResult>
    {
        public GetBranchByIdQuery(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}

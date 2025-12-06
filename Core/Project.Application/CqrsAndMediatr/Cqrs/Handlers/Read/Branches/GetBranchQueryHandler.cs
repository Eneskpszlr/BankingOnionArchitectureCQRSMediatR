using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Branches;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Branches;
using Project.Contract.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Read.Branches
{
    public class GetBranchQueryHandler : IRequestHandler<GetBranchQuery, List<GetBranchQueryResult>>
    {
        private readonly IBranchRepository _repository;

        public GetBranchQueryHandler(IBranchRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetBranchQueryResult>> Handle(GetBranchQuery request, CancellationToken cancellationToken)
        {
            var list = await _repository.GetAllAsync();

            return list.Select(x => new GetBranchQueryResult
            {
                Id = x.Id,
                BranchName = x.BranchName,
                Address = x.Address,
            }).ToList();
        }
    }
}

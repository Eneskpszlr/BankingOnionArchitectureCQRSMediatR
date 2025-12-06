using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Accounts;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Accounts;
using Project.Contract.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Read.Accounts
{
    public class GetAccountQueryHandler : IRequestHandler<GetAccountQuery, List<GetAccountQueryResult>>
    {
        private readonly IAccountRepository _repository;

        public GetAccountQueryHandler(IAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAccountQueryResult>> Handle(GetAccountQuery request, CancellationToken cancellationToken)
        {
            var list = await _repository.GetAllAsync();

            return list.Select(x => new GetAccountQueryResult
            {
                Id = x.Id,
                AccountNumber = x.AccountNumber,
                Balance = x.Balance,
                CustomerId = x.CustomerId,
                BranchId = x.BranchId,
            }).ToList();
        }
    }
}

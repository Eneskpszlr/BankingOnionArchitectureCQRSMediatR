using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Transactions;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Transactions;
using Project.Contract.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Read.Transactions
{
    public class GetTransactionQueryHandler : IRequestHandler<GetTransactionQuery, List<GetTransactionQueryResult>>
    {
        private readonly ITransactionRepository _repository;

        public GetTransactionQueryHandler(ITransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetTransactionQueryResult>> Handle(GetTransactionQuery request, CancellationToken cancellationToken)
        {
            var list = await _repository.GetAllAsync();

            return list.Select(x => new GetTransactionQueryResult
            {
                Id = x.Id,
                AccountId = x.AccountId,
                TargetAccountId = x.TargetAccountId,
                Amount = x.Amount,
                TransactionType = x.Type,
                Description = x.Description
            }).ToList();
        }
    }
}

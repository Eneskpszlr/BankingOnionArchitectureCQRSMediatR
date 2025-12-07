using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Transactions;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Transactions;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Read.Transactions
{
    public class GetTransactionByIdQueryHandler : IRequestHandler<GetTransactionByIdQuery, GetTransactionByIdQueryResult>
    {
        private readonly ITransactionRepository _repository;

        public GetTransactionByIdQueryHandler(ITransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetTransactionByIdQueryResult> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);
            if (entity == null)
                throw new NotFoundException("İşlem bulunamadı.");

            return new GetTransactionByIdQueryResult
            {
                Id = entity.Id,
                AccountId = entity.AccountId,
                TargetAccountId = entity.TargetAccountId,
                Amount = entity.Amount,
                TransactionType = entity.Type,
                Description = entity.Description
            };
        }
    }
}

using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Accounts;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Accounts;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Read.Accounts
{
    public class GetAccountByIdQueryHandler : IRequestHandler<GetAccountByIdQuery, GetAccountByIdQueryResult>
    {
        private readonly IAccountRepository _repository;

        public GetAccountByIdQueryHandler(IAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetAccountByIdQueryResult> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
        {
            var value = await _repository.GetByIdAsync(request.Id);

            if (value == null)
                throw new NotFoundException("Hesap bulunamadı.");

            return new GetAccountByIdQueryResult
            {
                Id = value.Id,
                AccountNumber = value.AccountNumber,
                Balance = value.Balance,
                CustomerId = value.CustomerId,
                BranchId = value.BranchId
            };
        }
    }
}

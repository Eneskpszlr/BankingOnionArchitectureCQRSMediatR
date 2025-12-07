using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Accounts;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Accounts;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;
using Project.Domain.Enums;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Accounts
{
    public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, CreateAccountCommandResult>
    {
        private readonly IAccountRepository _repository;

        public CreateAccountCommandHandler(IAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateAccountCommandResult> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            bool exist = _repository.Where(x => x.AccountNumber == request.AccountNumber).Any();
            if (exist)
                throw new BusinessException("Bu hesap numarası zaten kullanılmaktadır.");

            if (request.Balance < 0)
                throw new BusinessException("Başlangıç bakiyesi negatif olamaz.");

            var entity = new Account
            {
                AccountNumber = request.AccountNumber,
                Balance = request.Balance,
                CustomerId = request.CustomerId,
                BranchId = request.BranchId,
                CreatedDate = DateTime.Now,
                Status = DataStatus.Inserted
            };

            await _repository.CreateAsync(entity);

            return new CreateAccountCommandResult
            {
                EntityId = entity.Id
            };
        }
    }
}

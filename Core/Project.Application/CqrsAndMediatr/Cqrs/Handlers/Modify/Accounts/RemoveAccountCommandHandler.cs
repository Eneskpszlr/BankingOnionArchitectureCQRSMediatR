using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Accounts;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Accounts;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Enums;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Accounts
{
    public class RemoveAccountCommandHandler : IRequestHandler<RemoveAccountCommand, RemoveAccountCommandResult>
    {
        private readonly IAccountRepository _repository;

        public RemoveAccountCommandHandler(IAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<RemoveAccountCommandResult> Handle(RemoveAccountCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException("Silinmek istenen hesap bulunamadı.");

            entity.DeletedDate = DateTime.Now;
            entity.Status = DataStatus.Deleted;

            await _repository.DeleteAsync(entity);

            return new RemoveAccountCommandResult
            {
                EntityId = request.Id
            };
        }
    }
}

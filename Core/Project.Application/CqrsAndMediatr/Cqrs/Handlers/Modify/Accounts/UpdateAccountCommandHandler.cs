using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Accounts;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Accounts;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Accounts
{
    public class UpdateAccountCommandHandler : IRequestHandler<UpdateAccountCommand, UpdateAccountCommandResult>
    {
        private readonly IAccountRepository _repository;

        public UpdateAccountCommandHandler(IAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateAccountCommandResult> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException("Güncellenmek istenen hesap bulunamadı.");

            if (entity.AccountNumber != request.AccountNumber)
            {
                bool exists = _repository.Where(a => a.AccountNumber == request.AccountNumber).Any();
                if (exists)
                    throw new BusinessException("Bu hesap numarası başka bir hesabın üzerinde kayıtlıdır.");
            }

            if (request.Balance < 0)
                throw new BusinessException("Hesap bakiyesi negatif olamaz.");

            entity.AccountNumber = request.AccountNumber;
            entity.Balance = request.Balance;
            entity.BranchId = request.BranchId;
            entity.CustomerId = request.CustomerId;
            entity.UpdatedDate = DateTime.Now;
            entity.Status = DataStatus.Updated;

            await _repository.SaveChangesAsync();

            return new UpdateAccountCommandResult
            {
                EntityId = entity.Id
            };
        }
    }
}

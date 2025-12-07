using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Customers;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Customers;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Enums;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Customers
{
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, UpdateCustomerCommandResult>
    {
        private readonly ICustomerRepository _repository;

        public UpdateCustomerCommandHandler(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateCustomerCommandResult> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException("Güncellenmek istenen müşteri bulunamadı.");

            entity.FirstName = request.FirstName;
            entity.LastName = request.LastName;
            entity.Address = request.Address;
            entity.Phone = request.Phone;
            entity.Email = request.Email;
            entity.UpdatedDate = DateTime.Now;
            entity.Status = DataStatus.Updated;

            await _repository.SaveChangesAsync();

            return new UpdateCustomerCommandResult
            {
                EntityId = entity.Id
            };
        }
    }
}

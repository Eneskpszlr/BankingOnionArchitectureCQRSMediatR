using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Customers;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Customers;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Customers
{
    public class RemoveCustomerCommandHandler : IRequestHandler<RemoveCustomerCommand, RemoveCustomerCommandResult>
    {
        private readonly ICustomerRepository _repository;

        public RemoveCustomerCommandHandler(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<RemoveCustomerCommandResult> Handle( RemoveCustomerCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException("Silinmek istenen müşteri bulunamadı.");

            await _repository.DeleteAsync(entity);

            return new RemoveCustomerCommandResult
            {
                EntityId = request.Id
            };
        }
    }
}

using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Customers;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Customers;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Read.Customers
{
    public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, GetCustomerByIdQueryResult>
    {
        private readonly ICustomerRepository _repository;

        public GetCustomerByIdQueryHandler(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetCustomerByIdQueryResult> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException("Müşteri bulunamadı.");

            return new GetCustomerByIdQueryResult
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Address = entity.Address,
                IdentityNumber = entity.IdentityNumber,
                Phone = entity.Phone,
                Email = entity.Email
            };
        }
    }
}

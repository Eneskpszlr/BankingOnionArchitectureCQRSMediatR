using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Customers;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Customers;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Customers
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, CreateCustomerCommandResult>
    {
        private readonly ICustomerRepository _repository;
        public CreateCustomerCommandHandler(ICustomerRepository repository)
        {
            _repository = repository;
        }
        public async Task<CreateCustomerCommandResult> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            bool exist = _repository.Where(x => x.IdentityNumber == request.IdentityNumber).Any();
            if (exist)
                throw new BusinessException("Bu TC kimlik ile kayıtlı müşteri bulunmaktadır.");

            var entity = new Customer
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                IdentityNumber = request.IdentityNumber,
                Address = request.Address,
                Phone = request.Phone,
                Email = request.Email,
                CreatedDate = DateTime.Now,
                Status = Project.Domain.Enums.DataStatus.Inserted
            };

            await _repository.CreateAsync(entity);

            return new CreateCustomerCommandResult
            {
                EntityId = entity.Id
            };
        }
    }
}

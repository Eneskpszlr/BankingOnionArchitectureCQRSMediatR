using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Customers;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Customers;
using Project.Contract.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Read.Customers
{
    public class GetCustomerQueryHandler : IRequestHandler<GetCustomerQuery, List<GetCustomerQueryResult>>
    {
        private readonly ICustomerRepository _repository;

        public GetCustomerQueryHandler(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetCustomerQueryResult>> Handle(GetCustomerQuery request, CancellationToken cancellationToken)
        {
            var list = await _repository.GetAllAsync();

            return list
                .Select(x => new GetCustomerQueryResult
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Address = x.Address,
                    IdentityNumber = x.IdentityNumber,
                    Phone = x.Phone,
                    Email = x.Email
                }).ToList();
        }
    }
}

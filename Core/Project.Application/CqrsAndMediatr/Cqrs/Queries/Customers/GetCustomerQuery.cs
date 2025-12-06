using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Customers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Queries.Customers
{
    public class GetCustomerQuery : IRequest<List<GetCustomerQueryResult>>
    {
    }
}

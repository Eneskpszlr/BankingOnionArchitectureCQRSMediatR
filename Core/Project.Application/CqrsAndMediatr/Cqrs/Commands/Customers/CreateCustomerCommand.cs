using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Customers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Commands.Customers
{
    public class CreateCustomerCommand : IRequest<CreateCustomerCommandResult>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IdentityNumber { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }
}

using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Accounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Queries.Accounts
{
    public class GetAccountQuery : IRequest<List<GetAccountQueryResult>>
    {
    }
}

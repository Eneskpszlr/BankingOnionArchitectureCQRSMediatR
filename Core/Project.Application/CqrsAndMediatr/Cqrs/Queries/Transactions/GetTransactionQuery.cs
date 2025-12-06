using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Queries.Transactions
{
    public class GetTransactionQuery : IRequest<List<GetTransactionQueryResult>>
    {
    }
}

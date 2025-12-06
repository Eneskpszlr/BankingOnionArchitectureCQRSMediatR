using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Branches;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Queries.Branches
{
    public class GetBranchQuery : IRequest<List<GetBranchQueryResult>>
    {
    }
}

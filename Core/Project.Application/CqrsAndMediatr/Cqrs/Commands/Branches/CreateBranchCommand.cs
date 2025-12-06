using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Branches;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Commands.Branches
{
    public class CreateBranchCommand : IRequest<CreateBranchCommandResult>
    {
        public string BranchName { get; set; }
        public string Address { get; set; }
    }
}

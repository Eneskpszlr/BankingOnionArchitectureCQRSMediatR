using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Branches;

namespace Project.Application.CqrsAndMediatr.Cqrs.Commands.Branches
{
    public class UpdateBranchCommand : IRequest<UpdateBranchCommandResult>
    {
        public int Id { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }
    }
}

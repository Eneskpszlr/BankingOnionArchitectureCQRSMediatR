using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Branches;

namespace Project.Application.CqrsAndMediatr.Cqrs.Commands.Branches
{
    public class RemoveBranchCommand : IRequest<RemoveBranchCommandResult>
    {
        public RemoveBranchCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }
}

using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Accounts;

namespace Project.Application.CqrsAndMediatr.Cqrs.Commands.Accounts
{
    public class RemoveAccountCommand : IRequest<RemoveAccountCommandResult>
    {
        public RemoveAccountCommand(int id)
        {
            Id = id;
        }
        public int Id { get; set; }
    }
}

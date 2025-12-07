namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Branches
{
    using MediatR;
    using Project.Application.CqrsAndMediatr.Cqrs.Commands.Branches;
    using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Branches;
    using Project.Application.Exceptions;
    using Project.Contract.RepositoryInterfaces;
    using Project.Domain.Enums;

    public class RemoveBranchCommandHandler : IRequestHandler<RemoveBranchCommand, RemoveBranchCommandResult>
    {
        private readonly IBranchRepository _repository;

        public RemoveBranchCommandHandler(IBranchRepository repository)
        {
            _repository = repository;
        }

        public async Task<RemoveBranchCommandResult> Handle(RemoveBranchCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException("Silinmek istenen şube bulunamadı.");

            entity.DeletedDate = DateTime.Now;
            entity.Status = DataStatus.Deleted;

            await _repository.DeleteAsync(entity);

            return new RemoveBranchCommandResult
            {
                EntityId = request.Id
            };
        }
    }
}

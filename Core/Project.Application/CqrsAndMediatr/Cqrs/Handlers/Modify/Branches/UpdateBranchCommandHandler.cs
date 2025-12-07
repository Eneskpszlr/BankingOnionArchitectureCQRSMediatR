namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Branches
{
    using MediatR;
    using Project.Application.CqrsAndMediatr.Cqrs.Commands.Branches;
    using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Branches;
    using Project.Application.Exceptions;
    using Project.Contract.RepositoryInterfaces;
    using Project.Domain.Enums;

    public class UpdateBranchCommandHandler : IRequestHandler<UpdateBranchCommand, UpdateBranchCommandResult>
    {
        private readonly IBranchRepository _repository;

        public UpdateBranchCommandHandler(IBranchRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateBranchCommandResult> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);
            if (entity == null)
                throw new NotFoundException("Güncellenmek istenen şube bulunamadı.");

            entity.BranchName = request.BranchName;
            entity.Address = request.Address;
            entity.UpdatedDate = DateTime.Now;
            entity.Status = DataStatus.Updated;

            await _repository.SaveChangesAsync();

            return new UpdateBranchCommandResult
            {
                EntityId = entity.Id
            };
        }
    }
}

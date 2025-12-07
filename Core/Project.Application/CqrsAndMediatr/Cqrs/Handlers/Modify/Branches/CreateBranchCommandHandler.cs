namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Modify.Branches
{
    using MediatR;
    using Project.Application.CqrsAndMediatr.Cqrs.Commands.Branches;
    using Project.Application.CqrsAndMediatr.Cqrs.Results.WriteResults.Branches;
    using Project.Application.Exceptions;
    using Project.Contract.RepositoryInterfaces;
    using Project.Domain.Entities;
    using Project.Domain.Enums;

    public class CreateBranchCommandHandler : IRequestHandler<CreateBranchCommand, CreateBranchCommandResult>
    {
        private readonly IBranchRepository _repository;

        public CreateBranchCommandHandler(IBranchRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateBranchCommandResult> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
        {
            bool exist = _repository.Where(x => x.BranchName == request.BranchName).Any();
            if (exist)
                throw new BusinessException("Bu şube kodu zaten kullanılmaktadır.");

            var entity = new Branch
            {
                BranchName = request.BranchName,
                Address = request.Address,
                CreatedDate = DateTime.Now,
                Status = DataStatus.Inserted
            };

            await _repository.CreateAsync(entity);

            return new CreateBranchCommandResult
            {
                EntityId = entity.Id
            };
        }
    }
}

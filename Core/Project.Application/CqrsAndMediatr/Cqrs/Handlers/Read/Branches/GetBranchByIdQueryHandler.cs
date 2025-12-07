using MediatR;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Branches;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Branches;
using Project.Application.Exceptions;
using Project.Contract.RepositoryInterfaces;

namespace Project.Application.CqrsAndMediatr.Cqrs.Handlers.Read.Branches
{
    public class GetBranchByIdQueryHandler : IRequestHandler<GetBranchByIdQuery, GetBranchByIdQueryResult>
    {
        private readonly IBranchRepository _repository;

        public GetBranchByIdQueryHandler(IBranchRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetBranchByIdQueryResult> Handle(GetBranchByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);

            if (entity == null)
                throw new NotFoundException("Şube bulunamadı.");

            return new GetBranchByIdQueryResult
            {
                Id = entity.Id,
                BranchName = entity.BranchName,
                Address = entity.Address
            };
        }
    }
}

using AutoMapper;
using Project.Application.DTOClasses;
using Project.Application.ManagerInterfaces;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;

namespace Project.InnerInfrastructure.ManagerConcretes
{
    public class BranchManager(IBranchRepository repository, IMapper mapper) : BaseManager<BranchDto, Branch>(repository, mapper), IBranchManager
    {
        private readonly IBranchRepository _repository = repository;
    }
}

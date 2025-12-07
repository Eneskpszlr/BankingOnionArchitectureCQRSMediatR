using AutoMapper;
using Project.Application.DTOClasses;
using Project.Application.ManagerInterfaces;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;

namespace Project.InnerInfrastructure.ManagerConcretes
{
    public class AccountManager(IAccountRepository repository, IMapper mapper) : BaseManager<AccountDto, Account>(repository, mapper), IAccountManager
    {
        private readonly IAccountRepository _repository = repository;
    }
}

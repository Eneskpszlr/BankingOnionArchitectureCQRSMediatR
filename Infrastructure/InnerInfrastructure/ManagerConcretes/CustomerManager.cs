using AutoMapper;
using Project.Application.DTOClasses;
using Project.Application.ManagerInterfaces;
using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;

namespace Project.InnerInfrastructure.ManagerConcretes
{
    public class CustomerManager(ICustomerRepository repository, IMapper mapper) : BaseManager<CustomerDto, Customer>(repository, mapper), ICustomerManager
    {
        private readonly ICustomerRepository _repository = repository;
    }
}

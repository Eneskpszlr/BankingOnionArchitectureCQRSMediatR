using Project.Application.DTOClasses;
using Project.Domain.Entities;

namespace Project.Application.ManagerInterfaces
{
    public interface ICustomerManager : IManager<CustomerDto, Customer>
    {
    }
}

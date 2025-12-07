using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;
using Project.Persistence.ContextClasses;

namespace Project.Persistence.RepositoryConcretes
{
    public class CustomerRepository(MyContext context) : BaseRepository<Customer>(context), ICustomerRepository
    {
    }
}

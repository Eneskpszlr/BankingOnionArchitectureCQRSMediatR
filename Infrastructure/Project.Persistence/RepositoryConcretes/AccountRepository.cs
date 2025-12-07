using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;
using Project.Persistence.ContextClasses;

namespace Project.Persistence.RepositoryConcretes
{
    public class AccountRepository(MyContext context) : BaseRepository<Account>(context), IAccountRepository
    {
    }
}

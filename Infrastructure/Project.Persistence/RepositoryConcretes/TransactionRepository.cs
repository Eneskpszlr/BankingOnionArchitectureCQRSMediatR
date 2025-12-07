using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;
using Project.Persistence.ContextClasses;

namespace Project.Persistence.RepositoryConcretes
{
    public class TransactionRepository(MyContext context) : BaseRepository<Transaction>(context), ITransactionRepository
    {
    }
}

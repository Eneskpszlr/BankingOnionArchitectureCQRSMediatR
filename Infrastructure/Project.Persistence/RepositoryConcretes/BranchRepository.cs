using Project.Contract.RepositoryInterfaces;
using Project.Domain.Entities;
using Project.Persistence.ContextClasses;

namespace Project.Persistence.RepositoryConcretes
{
    public class BranchRepository(MyContext context) : BaseRepository<Branch>(context), IBranchRepository
    {
    }
}

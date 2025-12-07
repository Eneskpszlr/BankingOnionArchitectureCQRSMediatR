using Project.Application.DTOClasses;
using Project.Domain.Entities;

namespace Project.Application.ManagerInterfaces
{
    public interface IBranchManager : IManager<BranchDto, Branch>
    {
    }
}

using Project.Application.DTOClasses;
using Project.Domain.Entities;

namespace Project.Application.ManagerInterfaces
{
    public interface IAccountManager : IManager<AccountDto, Account>
    {
    }
}

using Microsoft.Extensions.DependencyInjection;
using Project.Application.ManagerInterfaces;
using Project.InnerInfrastructure.ManagerConcretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.InnerInfrastructure.DependencyResolvers
{
    public static class ManagerResolver
    {
        public static void AddManagerService(this IServiceCollection services)
        {
            services.AddScoped<ICustomerManager, CustomerManager>();
            services.AddScoped<IAccountManager, AccountManager>();
            services.AddScoped<ITransactionManager, TransactionManager>();
            services.AddScoped<IBranchManager, BranchManager>();
        }
    }
}

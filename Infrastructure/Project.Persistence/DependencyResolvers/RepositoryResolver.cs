using Microsoft.Extensions.DependencyInjection;
using Project.Contract.RepositoryInterfaces;
using Project.Persistence.RepositoryConcretes;

namespace Project.Persistence.DependencyResolvers
{
    public static class RepositoryResolver
    {
        public static void AddRepositoryService(this IServiceCollection services)
        {
            //services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>)); //Eger BaseRepository class'ınız abstract degilse ve generic ise ve bununla birlikte onu middleware servislerine eklemek istiyorsanız bu ifadeyi kullanırsınız...

            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<ITransactionRepository,TransactionRepository>();
            services.AddScoped<IBranchRepository, BranchRepository>();
        }
    }
}

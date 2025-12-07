using Microsoft.Extensions.DependencyInjection;
using Project.Application.MappingProfiles;

namespace Project.Application.DependencyResolvers
{
    public static class DtoMapperResolver
    {
        public static void AddDtoMapperService(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(DtoMappingProfile));
        }
    }

}

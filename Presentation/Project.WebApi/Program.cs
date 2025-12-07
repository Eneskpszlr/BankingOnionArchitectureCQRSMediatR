
using FluentValidation.AspNetCore;
using Project.Application.DependencyResolvers;
using Project.InnerInfrastructure.DependencyResolvers;
using Project.Persistence.DependencyResolvers;
using Project.ValidatorStructor.DependencyResolvers;
using Project.WebApi.DependencyResolvers;
using Project.WebApi.Filters;
using Project.WebApi.Middlewares;

namespace Project.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<ValidationFilter>();
            });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContextService();
            builder.Services.AddDtoMapperService();
            builder.Services.AddManagerService();
            builder.Services.AddRepositoryService();
            builder.Services.AddVmMapperService();
            builder.Services.AddApplicationServices();
            builder.Services.AddValidatorService();
            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddScoped<ValidationFilter>();

            var app = builder.Build();

            app.UseGlobalExceptionMiddleware();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

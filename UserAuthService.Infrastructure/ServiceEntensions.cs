using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UserAuthService.Application.Common.Repository.Implementation;
using UserAuthService.Application.Common.Repository.Interfaces;

namespace UserAuthService.Infrastructure;

public static class ServiceEntensions
{
    public static void ConfigureInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<DbContext>(
            options => options.UseNpgsql(
                connectionString, npgsql => npgsql.MigrationsAssembly(typeof(DbContext).Assembly.FullName)
            )
        );

        services.AddScoped<IUserRepository, UserRepository>();
    }
}
using ContactsSystem.EFCore;
using ContactsSystem.Repository.Interfaces;
using ContactsSystem.Repository.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
namespace ContactsSystem.Bootstrapper;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddContactsSystem(
     this IServiceCollection services,
     IConfiguration configuration)
    {
        string? connectionString =
            configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ContactsDbContext>(options =>
        {
            options
                .UseSqlServer(connectionString)
                .LogTo(message => Debug.WriteLine(message), LogLevel.Information)
                .EnableSensitiveDataLogging();
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddRepositoriesFromAssembly();

        services.AddServicesFromAssembly();

        return services;
    }
}
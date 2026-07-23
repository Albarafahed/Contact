using ContactsSystem.EFCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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
            options.UseSqlServer(connectionString));



        services.AddRepositoriesFromAssembly();

        services.AddServicesFromAssembly();


        return services;
    }
}
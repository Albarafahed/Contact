using ContactsSystem.Repository.Interfaces;
using ContactsSystem.Services;
using ContactsSystem.Services.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ContactsSystem.Bootstrapper;

public static class ServiceCollectionAutoRegistration
{
    public static IServiceCollection AddRepositoriesFromAssembly(
        this IServiceCollection services)
    {
        Assembly repositoryAssembly =
            typeof(IContactRepository).Assembly;


        var interfaceTypes =
            repositoryAssembly
            .GetTypes()
            .Where(t =>
                t.IsInterface &&
                t.Name.EndsWith("Repository"));


        foreach (var interfaceType in interfaceTypes)
        {
            var implementationType =
                repositoryAssembly
                .GetTypes()
                .FirstOrDefault(t =>
                    t.IsClass &&
                    !t.IsAbstract &&
                    interfaceType.IsAssignableFrom(t));



            if (implementationType != null)
            {
                services.AddScoped(
                    interfaceType,
                    implementationType);
            }
        }


        return services;
    }



    public static IServiceCollection AddServicesFromAssembly(
        this IServiceCollection services)
    {
        Assembly serviceAssembly =
            typeof(ContactService).Assembly;


        var serviceTypes =
            serviceAssembly
            .GetTypes()
            .Where(t =>
                t.IsClass &&
                !t.IsAbstract &&
                t.Name.EndsWith("Service"));


        foreach (var serviceType in serviceTypes)
        {
            services.AddScoped(serviceType);
        }


        return services;
    }
}
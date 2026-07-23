using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ContactsSystem.Presentation.WinForms.Navigation;

public static class ServiceCollectionAutoRegistration
{
    public static IServiceCollection AddPresentation(
        this IServiceCollection services)
    {
        services.AddSingleton<IFormNavigator, FormNavigator>();

        services.AddFormsFromAssembly();

        return services;
    }

    private static IServiceCollection AddFormsFromAssembly(
        this IServiceCollection services)
    {
        Assembly assembly = typeof(frmListContacts).Assembly;

        var formTypes = assembly
            .GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                typeof(Form).IsAssignableFrom(type));

        foreach (var formType in formTypes)
        {
            services.AddTransient(formType);
        }

        return services;
    }
}
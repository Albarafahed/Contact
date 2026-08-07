using ContactsSystem.Bootstrapper;
using ContactsSystem.Presentation.WinForms;
using ContactsSystem.Presentation.WinForms.Navigation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContactsSystem.Presentation
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            IConfiguration configuration =
                new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile(
                        "appsettings.json",
                        optional: false,
                        reloadOnChange: true)
                    .Build();

            var services = new ServiceCollection();

            services.AddSingleton<IConfiguration>(configuration);

            services.AddContactsSystem(configuration);

            services.AddPresentation();

            services.AddSingleton<IFormNavigator, FormNavigator>();

            using ServiceProvider provider =
                services.BuildServiceProvider(
                    new ServiceProviderOptions
                    {
                        ValidateOnBuild = true,
                        ValidateScopes = true
                    });

            var mainForm =
                provider.GetRequiredService<frmListContacts>();

            Application.Run(mainForm);
        }
    }
}
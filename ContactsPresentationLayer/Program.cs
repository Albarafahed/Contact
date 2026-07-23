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


            // Configuration
            services.AddSingleton<IConfiguration>(configuration);



            // EF Core + Repository + Services
            services.AddContactsSystem(configuration);



            // Forms + Navigation
            services.AddPresentation();



            using ServiceProvider provider =
                services.BuildServiceProvider(
                    new ServiceProviderOptions
                    {
                        ValidateOnBuild = true,
                        ValidateScopes = true
                    });



            Application.Run(
                provider.GetRequiredService<frmListContacts>());
        }
    }
}
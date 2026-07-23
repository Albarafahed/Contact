using _02.ContactsServiceLayer.Services;
using _05.ContactsDependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace _01.ContactsPresentationLayer
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Read Configuration
            IConfiguration configuration =
                new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            string connectionString =
                configuration.GetConnectionString("DefaultConnection");

            // Create DI Container
            var services = new ServiceCollection();

            // Register Layers (تم تسجيل الاثنين معاً)
            services.AddContacts(connectionString);
            services.AddCountries(connectionString);

            // Build Container
            ServiceProvider =
                services.BuildServiceProvider();

            // Resolve Service
            var contactService =
                ServiceProvider.GetRequiredService<ContactService>();
            var countryService =
                ServiceProvider.GetRequiredService<CountryService>();

            // Open Form
            Application.Run(
                new frmListContacts(contactService, countryService)
            );
        }
    }
}
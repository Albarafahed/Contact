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



            // قراءة appsettings.json
            IConfiguration configuration =
                new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile(
                    "appsettings.json",
                    optional: false,
                    reloadOnChange: true)
                .Build();




            // إنشاء DI Container
            var services = new ServiceCollection();




            // Configuration
            services.AddSingleton<IConfiguration>(configuration);




            // EF Core + Repository + Services
            services.AddContactsSystem(configuration);




            // تسجيل جميع Forms
            services.AddPresentation();




            // مهم: Scoped وليس Singleton
            services.AddScoped<IFormNavigator, FormNavigator>();




            // بناء الـ Provider
            using ServiceProvider provider =
                services.BuildServiceProvider(
                    new ServiceProviderOptions
                    {
                        ValidateOnBuild = true,
                        ValidateScopes = true
                    });




            // إنشاء Scope رئيسي للتطبيق
            using IServiceScope scope =
                provider.CreateScope();




            // جلب الفورم الرئيسي من نفس الـ Scope
            var mainForm =
                scope.ServiceProvider
                     .GetRequiredService<frmListContacts>();




            // تشغيل التطبيق
            Application.Run(mainForm);

        }
    }
}
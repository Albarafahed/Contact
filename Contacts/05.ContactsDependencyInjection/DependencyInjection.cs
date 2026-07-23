using Microsoft.Extensions.DependencyInjection;
using _02.ContactsServiceLayer.Services;
using _03.ContactsRepositoryLayer.Interfaces;
using _03.ContactsRepositoryLayer.Repositories;

namespace _05.ContactsDependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddContacts(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddScoped<IContactRepository>(provider =>
            {
                return new ContactRepository(connectionString);
            });

            services.AddScoped<ContactService>();

            return services;
        }

        // تم تصحيح الاسم وتسجيل الـ Repository الخاصة بالدول أيضاً
        public static IServiceCollection AddCountries(
          this IServiceCollection services,
          string connectionString)
        {
            // تأكد من استبدال CountryRepository بالاسم الفعلي عندك إذا كان مختلفاً
            services.AddScoped<ICountryRepository>(provider =>
            {
                return new CountryRepository(connectionString);
            });

            services.AddScoped<CountryService>();

            return services;
        }
    }
}
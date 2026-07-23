using _04.ContactsEFCoreLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;


namespace _04.ContactsEFCoreLayer.Data
{
    public static class DbContextFactory
    {

        public static ContactsDbContext Create()
        {

            IConfiguration configuration =
                new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();


            string ? connectionString =
                configuration.GetConnectionString("DefaultConnection");


            var options =
                new DbContextOptionsBuilder<ContactsDbContext>()
                .UseSqlServer(connectionString)
                .Options;


            return new ContactsDbContext(options);

        }

    }
}
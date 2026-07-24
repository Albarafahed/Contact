using Microsoft.EntityFrameworkCore;
using ContactsSystem.EFCore;

namespace _04.ContactsEFCoreLayer.Data
{
    public static class DbContextFactory
    {
        public static ContactsDbContext Create(string connectionString)
        {
            var options =
                new DbContextOptionsBuilder<ContactsDbContext>()
                .UseSqlServer(connectionString)
                .Options;


            return new ContactsDbContext(options);
        }
    }
}
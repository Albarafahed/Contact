using Microsoft.EntityFrameworkCore;

namespace ContactsSystem.EFCore.Data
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
using ContactsSystem.EFCore;
using ContactsSystem.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsSystem.Repository.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ContactsDbContext _context;

        public UnitOfWork(ContactsDbContext context)
        {
            _context = context;
        }
        public async Task<int> SaveChangesAsync()
        {
            int count = _context.ChangeTracker
                .Entries()
                .Count();

            Debug.WriteLine($"Tracked Entries: {count}");

            return await _context.SaveChangesAsync();
        }
    }
}

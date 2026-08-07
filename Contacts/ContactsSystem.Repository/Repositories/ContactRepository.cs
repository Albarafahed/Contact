#pragma warning disable IDE0290
using ContactsSystem.Contracts.Contacts;
using ContactsSystem.EFCore;
using ContactsSystem.EFCore.Entities;
using ContactsSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace ContactsSystem.Repository.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly ContactsDbContext _context;

        public ContactRepository(ContactsDbContext context)
        {
           
            _context = context;
        }

        public async Task<ContactDto?> GetByIdAsync(int id)
        {
            var contact = await _context.Contacts.AsNoTracking()
                .SingleOrDefaultAsync(c => c.ContactId == id);

            return contact == null ? null : MapToDto(contact);

        }

        public async Task<List<ContactDto>> GetAllAsync()
        {

            return await _context.Contacts.AsNoTracking()
                .Select(c => new ContactDto
                {
                    ContactId = c.ContactId,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    Phone = c.Phone,
                    Address = c.Address,
                    DateOfBirth = c.DateOfBirth,
                    CountryId = c.CountryId,
                    ImagePath = c.ImagePath ?? string.Empty
                })
                .ToListAsync();
        }

        public async Task<Contact> AddAsync(ContactDto contact)
        {
            var entity = new Contact
            {
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Email = contact.Email,
                Phone = contact.Phone,
                Address = contact.Address,
                DateOfBirth = contact.DateOfBirth,
                CountryId = contact.CountryId,
                ImagePath = string.IsNullOrWhiteSpace(contact.ImagePath)
                    ? null
                    : contact.ImagePath
            };

            await _context.Contacts.AddAsync(entity);

            return entity;
        }

        public async Task<bool> UpdateAsync(ContactDto contact)
        {
            var entity = await _context.Contacts
                .FindAsync(contact.ContactId);

            if (entity == null)
                return false;

            entity.FirstName = contact.FirstName;
            entity.LastName = contact.LastName;
            entity.Email = contact.Email;
            entity.Phone = contact.Phone;
            entity.Address = contact.Address;
            entity.DateOfBirth = contact.DateOfBirth;
            entity.CountryId = contact.CountryId;
            entity.ImagePath = string.IsNullOrWhiteSpace(contact.ImagePath)
                ? null
                : contact.ImagePath;

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Contacts
                .FindAsync(id);

            if (entity == null)
                return false;

            _context.Contacts.Remove(entity);

            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Contacts
                .AnyAsync(c => c.ContactId == id);
        }

        private static ContactDto MapToDto(Contact contact)
        {
            return new ContactDto
            {
                ContactId = contact.ContactId,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Email = contact.Email,
                Phone = contact.Phone,
                Address = contact.Address,
                DateOfBirth = contact.DateOfBirth,
                CountryId = contact.CountryId,
                ImagePath = contact.ImagePath ?? string.Empty
            };
        }

        public static void PreviewSQLUsingToQueryString(string SQLString)
        {
            Console.WriteLine("\nPreview SQL using ToQueryString():");
            Console.WriteLine("----------------------------------");
            Console.WriteLine(SQLString);
            Console.WriteLine();
        }
    }
}
        
using ContactsSystem.Contracts.Contacts;
using ContactsSystem.EFCore.Entities;

namespace ContactsSystem.Repository.Interfaces
{
    public interface IContactRepository
    {
      Task<ContactDto?> GetByIdAsync(int id);

        Task<List<ContactDto>> GetAllAsync();

        Task<Contact> AddAsync(ContactDto contact);

        Task<bool> UpdateAsync(ContactDto contact);

        Task<bool> DeleteAsync(int id);

        Task<bool> ExistsAsync(int id);
    }
}
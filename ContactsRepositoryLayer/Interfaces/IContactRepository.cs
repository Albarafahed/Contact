using _04.ContactsEFCoreLayer.Models;

namespace _03.ContactsRepositoryLayer.Interfaces
{
    public interface IContactRepository
    {
        Contact? GetById(int id);

        List<Contact> GetAll();

        int Add(Contact contact);

        bool Update(Contact contact);

        bool Delete(int id);

        bool Exists(int id);
    }
}
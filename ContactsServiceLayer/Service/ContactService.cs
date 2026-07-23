using _03.ContactsRepositoryLayer.Interfaces;
using _04.ContactsEFCoreLayer.Models;


namespace _02.ContactsServiceLayer.Services
{

    public class ContactService
    {


        private readonly IContactRepository _contactRepository;



        public ContactService(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }




        public Contact? GetContactById(int id)
        {

            return _contactRepository.GetById(id);

        }




        public List<Contact> GetAllContacts()
        {

            return _contactRepository.GetAll();

        }




        public int AddContact(Contact contact)
        {

            return _contactRepository.Add(contact);

        }

        public bool Save(Contact contact)
        {
            if (contact.ContactId == 0)
            {
                return _contactRepository.Add(contact) > 0;
            }
            else
            {
                return _contactRepository.Update(contact);
            }
        }




        public bool UpdateContact(Contact contact)
        {

            return _contactRepository.Update(contact);

        }




        public bool DeleteContact(int id)
        {

            return _contactRepository.Delete(id);

        }




        public bool IsContactExist(int id)
        {

            return _contactRepository.Exists(id);

        }



    }

}
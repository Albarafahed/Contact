using _03.ContactsRepositoryLayer.Interfaces;
using ContactsSystem.Contracts.Contact;

namespace _02.ContactsServiceLayer.Services
{
    public class ContactService
    {

        private readonly IContactRepository _contactRepository;


        public ContactService(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }



        public  ContactDT GetContactById(int id)
        {
           return _contactRepository.GetById(id);

        }



        public List<ContactDT> GetAllContacts()
        {

            return _contactRepository.GetAll();
               

        }



        public bool Save(ContactDT model)
        {

            if (model.ContactId == 0)
            {
               


                return _contactRepository.Add(model) > 0;

            }
            else
            {

             

                return _contactRepository.Update(model);

            }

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
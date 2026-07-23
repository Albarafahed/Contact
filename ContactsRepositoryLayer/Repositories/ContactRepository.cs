using _04.ContactsEFCoreLayer.Models;
using _03.ContactsRepositoryLayer.Interfaces;


namespace _03.ContactsRepositoryLayer.Repositories
{

    public class ContactRepository : IContactRepository
    {

        private readonly ContactsDbContext _context;


        public ContactRepository(ContactsDbContext context)
        {
            _context = context;
        }



        public Contact? GetById(int id)
        {

            return _context.Contacts
                .FirstOrDefault(c => c.ContactId == id);

        }



        public List<Contact> GetAll()
        {

            return _context.Contacts
                .ToList();

        }



        public int Add(Contact contact)
        {

            _context.Contacts.Add(contact);

            _context.SaveChanges();


            return contact.ContactId;

        }



        public bool Update(Contact contact)
        {

            _context.Contacts.Update(contact);


            return _context.SaveChanges() > 0;

        }




        public bool Delete(int id)
        {

            var contact =
                _context.Contacts
                .FirstOrDefault(c => c.ContactId == id);



            if (contact == null)
                return false;



            _context.Contacts.Remove(contact);


            return _context.SaveChanges() > 0;

        }




        public bool Exists(int id)
        {

            return _context.Contacts
                .Any(c => c.ContactId == id);

        }



    }

}
using _03.ContactsRepositoryLayer.Interfaces;
using _04.ContactsEFCoreLayer.Models;


namespace _03.ContactsRepositoryLayer.Repositories
{

    public class CountryRepository : ICountryRepository
    {

        private readonly ContactsDbContext _context;


        public CountryRepository(ContactsDbContext context)
        {
            _context = context;
        }



        public Country? GetById(int id)
        {
            return _context.Countries
                .FirstOrDefault(c => c.CountryId == id);
        }



        public Country? GetByName(string name)
        {
            return _context.Countries
                .FirstOrDefault(c => c.CountryName == name);
        }



        public List<Country> GetAll()
        {
            return _context.Countries
                .OrderBy(c => c.CountryName)
                .ToList();
        }



        public int Add(Country country)
        {

            _context.Countries.Add(country);

            _context.SaveChanges();

            return country.CountryId;

        }



        public bool Update(Country country)
        {

            _context.Countries.Update(country);

            return _context.SaveChanges() > 0;

        }



        public bool Delete(int id)
        {

            var country = GetById(id);


            if (country == null)
                return false;


            _context.Countries.Remove(country);


            return _context.SaveChanges() > 0;

        }



        public bool Exists(int id)
        {

            return _context.Countries
                .Any(c => c.CountryId == id);

        }



        public bool Exists(string name)
        {

            return _context.Countries
                .Any(c => c.CountryName == name);

        }


    }

}
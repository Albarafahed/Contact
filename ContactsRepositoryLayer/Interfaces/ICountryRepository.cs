using _04.ContactsEFCoreLayer.Models;


namespace _03.ContactsRepositoryLayer.Interfaces
{

    public interface ICountryRepository
    {

        Country? GetById(int id);


        Country? GetByName(string name);


        List<Country> GetAll();


        int Add(Country country);


        bool Update(Country country);


        bool Delete(int id);


        bool Exists(int id);


        bool Exists(string name);

    }

}
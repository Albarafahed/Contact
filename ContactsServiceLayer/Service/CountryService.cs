using _03.ContactsRepositoryLayer.Interfaces;
using _04.ContactsEFCoreLayer.Models;


namespace _02.ContactsServiceLayer.Services
{

    public class CountryService
    {

        private readonly ICountryRepository _countryRepository;



        public CountryService(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }




        public Country? GetCountryById(int id)
        {

            return _countryRepository.GetById(id);

        }




        public Country? GetCountryByName(string name)
        {

            return _countryRepository.GetByName(name);

        }




        public List<Country> GetAllCountries()
        {

            return _countryRepository.GetAll();

        }





        public int AddCountry(Country country)
        {

            return _countryRepository.Add(country);

        }




        public bool UpdateCountry(Country country)
        {

            return _countryRepository.Update(country);

        }





        public bool DeleteCountry(int id)
        {

            return _countryRepository.Delete(id);

        }





        public bool IsCountryExist(int id)
        {

            return _countryRepository.Exists(id);

        }





        public bool IsCountryExist(string name)
        {

            return _countryRepository.Exists(name);

        }


    }

}
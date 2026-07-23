using _03.ContactsRepositoryLayer.Interfaces;
using ContactsSystem.Contracts.Country;


namespace _02.ContactsServiceLayer.Services
{

    public class CountryService
    {

        private readonly ICountryRepository _countryRepository;



        public CountryService(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }




        public CountryDto? GetCountryById(int id)
        {

            return _countryRepository.GetById(id);

        }




        public CountryDto? GetCountryByName(string name)
        {

            return _countryRepository.GetByName(name);

        }




        public List<CountryDto> GetAllCountries()
        {

            return _countryRepository.GetAll();

        }





        public int AddCountry(CountryDto country)
        {

            return _countryRepository.Add(country);

        }




        public bool UpdateCountry(CountryDto country)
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
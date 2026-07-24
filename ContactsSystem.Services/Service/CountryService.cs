


using ContactsSystem.Contracts.Countries;
using ContactsSystem.Repository.Interfaces;

namespace ContactsSystem.Services.Services
{

    public class CountryService
    {

        private readonly ICountryRepository _countryRepository;

        public CountryService(ICountryRepository countryRepository)
            => _countryRepository = countryRepository;
       
        public async Task<CountryDto?> GetCountryByIdAsync(int id)
            => await _countryRepository.GetByIdAsync(id);

        public async Task<CountryDto?> GetCountryByNameAsync(string name)
            => await _countryRepository.GetByNameAsync(name);

        public async Task<List<CountryDto>> GetAllCountriesAsync()
            => await _countryRepository.GetAllAsync();

        public async Task<int> AddCountryAsync(CountryDto country)
            => await _countryRepository.AddAsync(country);

        public async Task<bool> UpdateCountryAsync(CountryDto country)
            => await _countryRepository.UpdateAsync(country);

        public async Task<bool> DeleteCountryAsync(int id)
            => await _countryRepository.DeleteAsync(id);
        public async Task<bool> IsCountryExistByIdAsync(int id)
            => await _countryRepository.ExistsByIdAsync(id);
       
        public async Task<bool> IsCountryExistByNameAsync(string name)
            => await _countryRepository.ExistsByNameAsync(name);
       
    }

}
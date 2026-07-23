using ContactsSystem.Contracts.Countries;

namespace ContactsSystem.Repository.Interfaces
{

    public interface ICountryRepository
    {

        Task<CountryDto?> GetByIdAsync(int id);


        Task<CountryDto?> GetByNameAsync(string name);


        Task<List<CountryDto>> GetAllAsync();


        Task<int> AddAsync(CountryDto country);


        Task<bool> UpdateAsync(CountryDto country);


        Task<bool> DeleteAsync(int id);


        Task<bool> ExistsByIdAsync(int id);


        Task<bool> ExistsByNameAsync(string name);

    }

}
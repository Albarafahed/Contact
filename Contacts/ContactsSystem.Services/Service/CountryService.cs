using ContactsSystem.Contracts.Countries;
using ContactsSystem.Repository.Interfaces;

namespace ContactsSystem.Services.Services;

public class CountryService
{
    private readonly ICountryRepository _countryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CountryService(
        ICountryRepository countryRepository,
        IUnitOfWork unitOfWork)
    {
        _countryRepository = countryRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<CountryDto?> GetCountryByIdAsync(int id)
        => _countryRepository.GetByIdAsync(id);

    public Task<CountryDto?> GetCountryByNameAsync(string name)
        => _countryRepository.GetByNameAsync(name);

    public Task<List<CountryDto>> GetAllCountriesAsync()
        => _countryRepository.GetAllAsync();

    public async Task<CountryDto?> AddCountryAsync(CountryDto country)
    {
        var entity =
            await _countryRepository.AddAsync(country);

        var rowsAffected =
            await _unitOfWork.SaveChangesAsync();

        if (rowsAffected <= 0)
            return null;

        return new CountryDto
        {
            CountryId = entity.CountryId,
            CountryName = entity.CountryName
        };
    }

    public async Task<bool> UpdateCountryAsync(CountryDto country)
    {
        var updated =
            await _countryRepository.UpdateAsync(country);

        if (!updated)
            return false;

        return await _unitOfWork.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteCountryAsync(int id)
    {
        var deleted =
            await _countryRepository.DeleteAsync(id);

        if (!deleted)
            return false;

        return await _unitOfWork.SaveChangesAsync() > 0;
    }

    public Task<bool> IsCountryExistByIdAsync(int id)
        => _countryRepository.ExistsByIdAsync(id);

    public Task<bool> IsCountryExistByNameAsync(string name)
        => _countryRepository.ExistsByNameAsync(name);
}
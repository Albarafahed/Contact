#pragma warning disable IDE0290
using ContactsSystem.Contracts.Countries;
using ContactsSystem.EFCore;
using ContactsSystem.EFCore.Entities;
using ContactsSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace ContactsSystem.Repository.Repositories;

public class CountryRepository : ICountryRepository
{
    private readonly ContactsDbContext _context;

    public CountryRepository(ContactsDbContext context)
    {
        _context = context;
    }

    public async Task<CountryDto?> GetByIdAsync(int id)
    {
        var country = await _context.Countries
            .AsNoTracking()
            .SingleOrDefaultAsync(c => c.CountryId == id);

        return country is null ? null : MapToDto(country);
    }

    public async Task<CountryDto?> GetByNameAsync(string name)
    {
        var country = await _context.Countries
            .AsNoTracking()
            .SingleOrDefaultAsync(c => c.CountryName == name);

        return country is null ? null : MapToDto(country);
    }

    public async Task<List<CountryDto>> GetAllAsync()
    {
        return await _context.Countries
            .AsNoTracking()
            .OrderBy(c => c.CountryName)
            .Select(c => new CountryDto
            {
                CountryId = c.CountryId,
                CountryName = c.CountryName ?? string.Empty,
                Code = c.Code ?? string.Empty,
                PhoneCode = c.PhoneCode ?? string.Empty
            })
            .ToListAsync();
    }

    public async Task<Country> AddAsync(CountryDto country)
    {
        var countryEntity = new Country
        {
            CountryName = country.CountryName,
            Code = country.Code,
            PhoneCode = country.PhoneCode
        };

       

        await _context.Countries.AddAsync(countryEntity);

        return countryEntity;
    }

    public async Task<bool> UpdateAsync(CountryDto country)
    {
        var countryEntity = await _context.Countries
            .FindAsync(country.CountryId);

        if (countryEntity is null)
            return false;

        countryEntity.CountryName = country.CountryName;
        countryEntity.Code = country.Code;
        countryEntity.PhoneCode = country.PhoneCode;

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Countries
                 .FindAsync(id);

        if (entity == null)
            return false;

        _context.Countries.Remove(entity);

        return true;
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _context.Countries
            .AnyAsync(c => c.CountryId == id);
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _context.Countries
            .AnyAsync(c => c.CountryName == name);
    }

    private static CountryDto MapToDto(Country country)
    {
        return new CountryDto
        {
            CountryId = country.CountryId,
            CountryName = country.CountryName ?? string.Empty,
            Code = country.Code ?? string.Empty,
            PhoneCode = country.PhoneCode ?? string.Empty
        };
    }
}
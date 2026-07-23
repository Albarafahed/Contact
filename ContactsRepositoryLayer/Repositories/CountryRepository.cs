
using ContactsSystem.Contracts.Countries;
using ContactsSystem.EFCore;
using ContactsSystem.EFCore.Entities;
using ContactsSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace _03.ContactsRepositoryLayer.Repositories
{

    public class CountryRepository : ICountryRepository
    {

        private readonly ContactsDbContext _context;


        public CountryRepository(ContactsDbContext context)
        {
            _context = context;
        }



        public async Task<CountryDto?> GetByIdAsync(int id)
        {
            var countryEntity = await _context.Countries
                .FirstOrDefaultAsync(c => c.CountryId == id);
            if(countryEntity == null) {
                return null!;
            }
            return new CountryDto
            {
                CountryId = countryEntity.CountryId,
                CountryName = countryEntity.CountryName ?? string.Empty,
                Code = countryEntity.Code ?? string.Empty,
                PhoneCode = countryEntity.PhoneCode ?? string.Empty
            };
        }



        public async Task<CountryDto?> GetByNameAsync(string name)
        {
            var countryEntity = await _context.Countries
                .FirstOrDefaultAsync(c => c.CountryName == name);
            if(countryEntity == null) {
                return null!;
            }
            return new CountryDto
            {
                CountryId = countryEntity.CountryId,
                CountryName = countryEntity.CountryName ?? string.Empty,
                Code = countryEntity.Code ?? string.Empty,
                PhoneCode = countryEntity.PhoneCode ?? string.Empty
            };
        }



        public async Task<List<CountryDto>> GetAllAsync()
        {
            return await _context.Countries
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



        public async Task<int> AddAsync(CountryDto country)
        {

            var countryEntity = new Country
            {
                CountryId = country.CountryId,
                CountryName = country.CountryName,
                Code = country.Code,
                PhoneCode = country.PhoneCode
            };

            _context.Countries.Add(countryEntity);

            await _context.SaveChangesAsync();

            return country.CountryId;

        }



        public async Task<bool> UpdateAsync(CountryDto country)
        {

            var countryEntity = new Country
            {
                CountryId = country.CountryId,
                CountryName = country.CountryName,
                Code = country.Code,
                PhoneCode = country.PhoneCode
            };

            _context.Countries.Update(countryEntity);

            await _context.SaveChangesAsync();

            return true;

        }



        public async Task<bool> DeleteAsync(int id)
        {

            var country = await GetByIdAsync(id);


            if (country == null)
                return false;

            var entityEntry = new Country
            {
                CountryId = country.CountryId,
                CountryName = country.CountryName,
                Code = country.Code,
                PhoneCode = country.PhoneCode
            };
            _context.Countries.Remove(entityEntry);


            return await _context.SaveChangesAsync() > 0;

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


    }

}
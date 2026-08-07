using ContactsSystem.Contracts.Contacts;
using ContactsSystem.Repository.Interfaces;

namespace ContactsSystem.Services.Services;

public class ContactService
{
    private readonly IContactRepository _contactRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ContactService(
        IContactRepository contactRepository,
        IUnitOfWork unitOfWork)
    {
        _contactRepository = contactRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<ContactDto?> GetContactByIdAsync(int id)
        => _contactRepository.GetByIdAsync(id);

    public Task<List<ContactDto>> GetAllContactsAsync()
        => _contactRepository.GetAllAsync();

    public async Task<bool> SaveAsync(ContactDto model)
    {
        if (model.ContactId == 0)
        {
            var entity =
                await _contactRepository.AddAsync(model);

            var rowsAffected =
                await _unitOfWork.SaveChangesAsync();

            if (rowsAffected <= 0)
                return false;

            model.ContactId = entity.ContactId;

            return true;
        }

        var updated =
            await _contactRepository.UpdateAsync(model);

        if (!updated)
            return false;

        return await _unitOfWork.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteContactAsync(int id)
    {
        var deleted =
            await _contactRepository.DeleteAsync(id);

        if (!deleted)
            return false;

        return await _unitOfWork.SaveChangesAsync() > 0;
    }

    public Task<bool> IsContactExistAsync(int id)
        => _contactRepository.ExistsAsync(id);
}
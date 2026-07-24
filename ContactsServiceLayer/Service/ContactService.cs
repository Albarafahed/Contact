

using ContactsSystem.Contracts.Contacts;
using ContactsSystem.Repository.Interfaces;
using System.Net.NetworkInformation;

namespace ContactsSystem.Services.Services
{

    public class ContactService
    {

        private readonly IContactRepository _contactRepository;


        public ContactService(IContactRepository contactRepository)
            => _contactRepository = contactRepository;


        public async Task<ContactDto> GetContactByIdAsync(int id)
            => await _contactRepository.GetByIdAsync(id);


        public async Task<List<ContactDto>> GetAllContactsAsync() 
            => await _contactRepository.GetAllAsync();

        public async Task<bool> SaveAsync(ContactDto model)
        {

            if (model.ContactId == 0)
            {

                 model.ContactId = await _contactRepository.AddAsync(model);

                return model.ContactId > 0;

            }
            else
            {



                return await _contactRepository.UpdateAsync(model);

            }

        }

        public async Task<bool> DeleteContactAsync(int id)
            => await _contactRepository.DeleteAsync(id);


        public async Task<bool> IsContactExistAsync(int id) 
            => await _contactRepository.ExistsAsync(id);
       

    }
}
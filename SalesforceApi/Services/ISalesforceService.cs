using SalesforceApi.Models;

namespace SalesforceApi.Services
{
    public interface ISalesforceService
    {
        Task<bool> CreateContact(Contact contact);

        Task<List<Contact>> GetContactsAsync();
    }
}
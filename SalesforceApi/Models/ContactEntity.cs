namespace SalesforceApi.Models
{
    public class ContactEntity
    {
        public int Id { get; set; }

        public string? SalesforceId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }
    }
}

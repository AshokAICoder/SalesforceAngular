using Microsoft.EntityFrameworkCore;
using SalesforceApi.Models;

namespace SalesforceApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ContactEntity> Contacts { get; set; }
    }
}
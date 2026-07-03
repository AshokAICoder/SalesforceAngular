using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using SalesforceApi.Data;
using SalesforceApi.Models;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesforceApi.Services
{
    public class SalesforceSyncService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public SalesforceSyncService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();

                var salesforceService = scope.ServiceProvider.GetRequiredService<ISalesforceService>();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var contacts = await salesforceService.GetContactsAsync();

                foreach (var item in contacts)
                {
                    bool exists = db.Contacts.Any(x => x.SalesforceId == item.SalesforceId);

                    if (!exists)
                    {
                        db.Contacts.Add(new ContactEntity
                        {
                            SalesforceId = item.SalesforceId,
                            FirstName = item.FirstName,
                            LastName = item.LastName,
                            Email = item.Email,
                            Phone = item.Phone
                        });
                    }
                }

                await db.SaveChangesAsync();

                await Task.Delay(30000, stoppingToken);
            }
        }
    }
}

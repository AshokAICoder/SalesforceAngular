using Microsoft.AspNetCore.Mvc;
using SalesforceApi.Models;
using SalesforceApi.Services;
namespace SalesforceApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController : ControllerBase
    {
        private readonly ISalesforceService _salesforceService;

        public ContactController(ISalesforceService salesforceService)
        {
            _salesforceService = salesforceService;
        }
        [HttpPost]
    public async Task<IActionResult> Save(Contact contact)
        {
            var result = await _salesforceService.CreateContact(contact);

            if (result)
            {
                return Ok(new
                {
                    Message = "Contact Created in Salesforce Successfully"
                });
            }
            return BadRequest(new
            {
                Message = "Failed to Create Contact in Salesforce"
            });
        }
    }
}
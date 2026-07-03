using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SalesforceApi.Models;
using System.Net.Http.Headers;
using System.Text;

namespace SalesforceApi.Services
{
    public class SalesforceService : ISalesforceService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public SalesforceService(IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClient = new HttpClient();
        }

        public async Task<bool> CreateContact(Contact contact)
        {
            var loginUrl = _configuration["Salesforce:LoginUrl"];
            var clientId = _configuration["Salesforce:ClientId"];
            var clientSecret = _configuration["Salesforce:ClientSecret"];
            //var username = _configuration["Salesforce:Username"];
            //var password = _configuration["Salesforce:Password"];
            //var securityToken = _configuration["Salesforce:SecurityToken"];

            var tokenRequest = new Dictionary<string, string>
                                {
                                    { "grant_type", "client_credentials" },
                                    { "client_id", clientId },
                                    { "client_secret", clientSecret }
                                };

            var tokenResponse = await _httpClient.PostAsync(
                $"{loginUrl}/services/oauth2/token",
                new FormUrlEncodedContent(tokenRequest));

            Console.WriteLine($"LoginUrl: {loginUrl}");
            //Console.WriteLine($"Username: {username}");
            //Console.WriteLine($"Password+Token: {password + securityToken}");
            Console.WriteLine($"ClientId: {clientId}");
            Console.WriteLine($"ClientSecret: {clientSecret}");

            if (!tokenResponse.IsSuccessStatusCode)
            {
                var error = await tokenResponse.Content.ReadAsStringAsync();
                throw new Exception(error);
            }

            var tokenContent = await tokenResponse.Content.ReadAsStringAsync();

            dynamic token = JsonConvert.DeserializeObject(tokenContent);

            string accessToken = token.access_token;
            string instanceUrl = token.instance_url;

            //dynamic token = JsonConvert.DeserializeObject(await tokenResponse.Content.ReadAsStringAsync());

            //string accessToken = token.access_token;
            //string instanceUrl = token.instance_url;

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            var salesforceContact = new
            {
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Email = contact.Email,
                Phone = contact.Phone
            };

            var json = JsonConvert.SerializeObject(salesforceContact);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                $"{instanceUrl}/services/data/v62.0/sobjects/Contact",
                content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }

            return true;
        }

        public async Task<List<Contact>> GetContactsAsync()
        {
            var loginUrl = _configuration["Salesforce:LoginUrl"];
            var clientId = _configuration["Salesforce:ClientId"];
            var clientSecret = _configuration["Salesforce:ClientSecret"];

            var tokenRequest = new Dictionary<string, string>
    {
        { "grant_type", "client_credentials" },
        { "client_id", clientId },
        { "client_secret", clientSecret }
    };

            var tokenResponse = await _httpClient.PostAsync(
                $"{loginUrl}/services/oauth2/token",
                new FormUrlEncodedContent(tokenRequest));

            var tokenContent = await tokenResponse.Content.ReadAsStringAsync();

            dynamic token = JsonConvert.DeserializeObject(tokenContent);

            string accessToken = token.access_token;
            string instanceUrl = token.instance_url;

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            var query =
                "SELECT Id, FirstName, LastName, Email, Phone FROM Contact where CreatedDate = TODAY";

            var response = await _httpClient.GetAsync(
                $"{instanceUrl}/services/data/v62.0/query?q={Uri.EscapeDataString(query)}");

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            dynamic result = JsonConvert.DeserializeObject(json);

            List<Contact> contacts = new List<Contact>();

            foreach (var item in result.records)
            {
                contacts.Add(new Contact
                {
                    SalesforceId = item.Id,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    Email = item.Email,
                    Phone = item.Phone
                });
            }

            return contacts;
        }
    }
}
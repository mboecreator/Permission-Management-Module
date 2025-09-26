using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Collections.Generic;
using PermissionsModule.Shared;

namespace PermissionsModule.Web.Services
{
    public class ApiClient
    {
        private readonly IHttpClientFactory _factory;
        public ApiClient(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        public async Task<IEnumerable<UserDto>> GetUsersAsync()
        {
            var client = _factory.CreateClient("PermissionsApi");
            var res = await client.GetAsync("/api/users");
            res.EnsureSuccessStatusCode();
            var stream = await res.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<IEnumerable<UserDto>>(stream, new JsonSerializerOptions{PropertyNameCaseInsensitive=true});
        }

        public async Task<string> CallSecureAsync(string apiKey)
        {
            var client = _factory.CreateClient("PermissionsApi");
            client.DefaultRequestHeaders.Add("X-API-KEY", apiKey);
            var res = await client.GetAsync("/api/users/secure");
            if (!res.IsSuccessStatusCode) return null;
            return await res.Content.ReadAsStringAsync();
        }
    }
}

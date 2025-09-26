using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication; // GetTokenAsync
using System.Net.Http.Headers;
using System.Text.Json;
using PermissionsModule.Shared;

namespace Web.Controllers
{
    [Authorize]
    public class RolesController : Controller
    {
        private readonly IHttpClientFactory _factory;
        private readonly IConfiguration _configuration;

        public RolesController(IHttpClientFactory factory, IConfiguration configuration)
        {
            _factory = factory;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var apiBase = _configuration["Api:BaseUrl"] ?? "https://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await client.GetAsync($"{apiBase}/api/roles");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = $"API error: {response.StatusCode}";
                return View(new List<RoleDto>());
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            var payload = await JsonSerializer.DeserializeAsync<ApiResponse<List<RoleDto>>>(stream, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(payload?.Data ?? new List<RoleDto>());
        }

        public IActionResult Create()
        {
            return View(new RoleDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoleDto role)
        {
            if (!ModelState.IsValid)
            {
                return View(role);
            }

            var apiBase = _configuration["Api:BaseUrl"] ?? "https://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var json = JsonSerializer.Serialize(role);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{apiBase}/api/roles", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Error = $"Failed to create role: {response.StatusCode}";
                return View(role);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var apiBase = _configuration["Api:BaseUrl"] ?? "https://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await client.GetAsync($"{apiBase}/api/roles/{id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            var role = await JsonSerializer.DeserializeAsync<RoleDto>(stream, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(role);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, RoleDto role)
        {
            if (!ModelState.IsValid)
            {
                return View(role);
            }

            var apiBase = _configuration["Api:BaseUrl"] ?? "https://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var json = JsonSerializer.Serialize(role);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"{apiBase}/api/roles/{id}", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Error = $"Failed to update role: {response.StatusCode}";
                return View(role);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var apiBase = _configuration["Api:BaseUrl"] ?? "https://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await client.DeleteAsync($"{apiBase}/api/roles/{id}");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ManagePermissions(int id)
        {
            var apiBase = _configuration["Api:BaseUrl"] ?? "https://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            // Get role
            var roleResponse = await client.GetAsync($"{apiBase}/api/roles/{id}");
            if (!roleResponse.IsSuccessStatusCode)
            {
                return NotFound();
            }

            using var roleStream = await roleResponse.Content.ReadAsStreamAsync();
            var role = await JsonSerializer.DeserializeAsync<RoleDto>(roleStream, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Get all permissions
            var permResponse = await client.GetAsync($"{apiBase}/api/permissions");
            var permissions = new List<PermissionDto>();
            if (permResponse.IsSuccessStatusCode)
            {
                using var permStream = await permResponse.Content.ReadAsStreamAsync();
                var permPayload = await JsonSerializer.DeserializeAsync<ApiResponse<List<PermissionDto>>>(permStream, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                permissions = permPayload?.Data ?? new List<PermissionDto>();
            }

            // Get role permissions
            var rolePermResponse = await client.GetAsync($"{apiBase}/api/roles/{id}/permissions");
            var rolePermissions = new List<PermissionDto>();
            if (rolePermResponse.IsSuccessStatusCode)
            {
                using var rolePermStream = await rolePermResponse.Content.ReadAsStreamAsync();
                var rolePermPayload = await JsonSerializer.DeserializeAsync<ApiResponse<List<PermissionDto>>>(rolePermStream, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                rolePermissions = rolePermPayload?.Data ?? new List<PermissionDto>();
            }

            ViewBag.Role = role;
            ViewBag.Permissions = permissions;
            ViewBag.RolePermissions = rolePermissions;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AssignPermission(int roleId, int permissionId)
        {
            var apiBase = _configuration["Api:BaseUrl"] ?? "https://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await client.PostAsync($"{apiBase}/api/roles/{roleId}/permissions/{permissionId}", null);
            return RedirectToAction("ManagePermissions", new { id = roleId });
        }

        [HttpPost]
        public async Task<IActionResult> RemovePermission(int roleId, int permissionId)
        {
            var apiBase = _configuration["Api:BaseUrl"] ?? "https://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await client.DeleteAsync($"{apiBase}/api/roles/{roleId}/permissions/{permissionId}");
            return RedirectToAction("ManagePermissions", new { id = roleId });
        }
    }
}
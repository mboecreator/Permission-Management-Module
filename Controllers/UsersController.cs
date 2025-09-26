using Microsoft.AspNetCore.Mvc;
using PermissionsModule.Shared;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PermissionsModule.Web.Controllers
{
    [Authorize(Policy = "CanManageUsers")]
    public class UsersController : Controller
    {
        private readonly PermissionsModule.Web.Services.ApiClient _api;
        private readonly IHttpClientFactory _factory;
        private readonly IConfiguration _configuration;

        public UsersController(PermissionsModule.Web.Services.ApiClient api, IHttpClientFactory factory, IConfiguration configuration)
        {
            _api = api;
            _factory = factory;
            _configuration = configuration;
        }

        // Display users via API for current profile
        public async Task<IActionResult> Index()
        {
            var currentProfileIdStr = HttpContext.Session.GetString("CurrentProfileId");
            if (string.IsNullOrEmpty(currentProfileIdStr))
            {
                return RedirectToAction("Profiles", "Account");
            }
            var profileId = int.Parse(currentProfileIdStr);

            var users = new List<UserDto>();
            try
            {
                var apiBase = _configuration["Api:BaseUrl"] ?? "http://localhost:5003";
                var client = _factory.CreateClient();

                var token = await HttpContext.GetTokenAsync("access_token");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await client.GetAsync($"{apiBase}/api/profiles/{profileId}/users");
                if (response.IsSuccessStatusCode)
                {
                    using var stream = await response.Content.ReadAsStreamAsync();
                    var payload = await JsonSerializer.DeserializeAsync<ApiResponse<List<UserDto>>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    users = payload?.Data ?? new List<UserDto>();
                }
            }
            catch { /* ignore for demo; log in production */ }

            // Role-based restrictions
            var isOwner = User.HasClaim("role", "Owner");
            ViewData["CanManageUsers"] = isOwner || User.HasClaim("permission", "ManageUsers");
            ViewData["CurrentProfileId"] = profileId;

            return View(users);
        }

        [Authorize(Policy = "OwnerPermission")]
        public IActionResult Create()
        {
            var currentProfileIdStr = HttpContext.Session.GetString("CurrentProfileId");
            if (string.IsNullOrEmpty(currentProfileIdStr))
            {
                return RedirectToAction("Profiles", "Account");
            }
            ViewBag.CurrentProfileId = int.Parse(currentProfileIdStr);
            return View(new UserDto());
        }

        [HttpPost]
        [Authorize(Policy = "OwnerPermission")]
        public async Task<IActionResult> Create(UserDto user)
        {
            var currentProfileIdStr = HttpContext.Session.GetString("CurrentProfileId");
            if (!ModelState.IsValid)
            {
                ViewBag.CurrentProfileId = currentProfileIdStr;
                return View(user);
            }

            if (string.IsNullOrEmpty(currentProfileIdStr))
            {
                return RedirectToAction("Profiles", "Account");
            }
            var profileId = int.Parse(currentProfileIdStr);

            var apiBase = _configuration["Api:BaseUrl"] ?? "http://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            user.ProfileId = profileId; // Associate with current profile
            var json = JsonSerializer.Serialize(user);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{apiBase}/api/profiles/{profileId}/users", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Error = $"Failed to create user: {response.StatusCode}";
                ViewBag.CurrentProfileId = profileId;
                return View(user);
            }
        }

        [Authorize(Policy = "CanManageUsers")]
        public async Task<IActionResult> Edit(int id)
        {
            var currentProfileIdStr = HttpContext.Session.GetString("CurrentProfileId");
            if (string.IsNullOrEmpty(currentProfileIdStr))
            {
                return RedirectToAction("Profiles", "Account");
            }
            var profileId = int.Parse(currentProfileIdStr);

            var apiBase = _configuration["Api:BaseUrl"] ?? "http://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await client.GetAsync($"{apiBase}/api/profiles/{profileId}/users/{id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            var user = await JsonSerializer.DeserializeAsync<UserDto>(stream, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            ViewBag.CurrentProfileId = profileId;
            return View(user);
        }

        [HttpPost]
        [Authorize(Policy = "CanManageUsers")]
        public async Task<IActionResult> Edit(int id, UserDto user)
        {
            var currentProfileIdStr = HttpContext.Session.GetString("CurrentProfileId");
            if (!ModelState.IsValid)
            {
                ViewBag.CurrentProfileId = currentProfileIdStr;
                return View(user);
            }

            if (string.IsNullOrEmpty(currentProfileIdStr))
            {
                return RedirectToAction("Profiles", "Account");
            }
            var profileId = int.Parse(currentProfileIdStr);

            var apiBase = _configuration["Api:BaseUrl"] ?? "http://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var json = JsonSerializer.Serialize(user);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"{apiBase}/api/profiles/{profileId}/users/{id}", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Error = $"Failed to update user: {response.StatusCode}";
                ViewBag.CurrentProfileId = profileId;
                return View(user);
            }
        }

        [HttpPost]
        [Authorize(Policy = "OwnerPermission")]
        public async Task<IActionResult> Delete(int id)
        {
            var currentProfileIdStr = HttpContext.Session.GetString("CurrentProfileId");
            if (string.IsNullOrEmpty(currentProfileIdStr))
            {
                return RedirectToAction("Profiles", "Account");
            }
            var profileId = int.Parse(currentProfileIdStr);

            var apiBase = _configuration["Api:BaseUrl"] ?? "http://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await client.DeleteAsync($"{apiBase}/api/profiles/{profileId}/users/{id}");
            return RedirectToAction("Index");
        }

        [Authorize(Policy = "CanAssignRoles")]
        public async Task<IActionResult> ManageRoles(int id)
        {
            var currentProfileIdStr = HttpContext.Session.GetString("CurrentProfileId");
            if (string.IsNullOrEmpty(currentProfileIdStr))
            {
                return RedirectToAction("Profiles", "Account");
            }
            var profileId = int.Parse(currentProfileIdStr);

            var apiBase = _configuration["Api:BaseUrl"] ?? "http://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            // Get user for current profile
            var userResponse = await client.GetAsync($"{apiBase}/api/profiles/{profileId}/users/{id}");
            if (!userResponse.IsSuccessStatusCode)
            {
                return NotFound();
            }

            using var userStream = await userResponse.Content.ReadAsStreamAsync();
            var user = await JsonSerializer.DeserializeAsync<UserDto>(userStream, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Get all roles for profile
            var roleResponse = await client.GetAsync($"{apiBase}/api/profiles/{profileId}/roles");
            var roles = new List<RoleDto>();
            if (roleResponse.IsSuccessStatusCode)
            {
                using var roleStream = await roleResponse.Content.ReadAsStreamAsync();
                var rolePayload = await JsonSerializer.DeserializeAsync<ApiResponse<List<RoleDto>>>(roleStream, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                roles = rolePayload?.Data ?? new List<RoleDto>();
            }

            // Get user roles for profile
            var userRoleResponse = await client.GetAsync($"{apiBase}/api/profiles/{profileId}/users/{id}/roles");
            var userRoles = new List<RoleDto>();
            if (userRoleResponse.IsSuccessStatusCode)
            {
                using var userRoleStream = await userRoleResponse.Content.ReadAsStreamAsync();
                var userRolePayload = await JsonSerializer.DeserializeAsync<ApiResponse<List<RoleDto>>>(userRoleStream, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                userRoles = userRolePayload?.Data ?? new List<RoleDto>();
            }

            ViewBag.User = user;
            ViewBag.Roles = roles;
            ViewBag.UserRoles = userRoles;
            ViewBag.CurrentProfileId = profileId;

            return View();
        }

        [HttpPost]
        [Authorize(Policy = "OwnerPermission")]
        public async Task<IActionResult> AssignRole(int userId, int roleId)
        {
            var currentProfileIdStr = HttpContext.Session.GetString("CurrentProfileId");
            if (string.IsNullOrEmpty(currentProfileIdStr))
            {
                return RedirectToAction("Profiles", "Account");
            }
            var profileId = int.Parse(currentProfileIdStr);

            var apiBase = _configuration["Api:BaseUrl"] ?? "http://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await client.PostAsync($"{apiBase}/api/profiles/{profileId}/users/{userId}/roles/{roleId}", null);
            return RedirectToAction("ManageRoles", new { id = userId });
        }

        [HttpPost]
        [Authorize(Policy = "OwnerPermission")]
        public async Task<IActionResult> RemoveRole(int userId, int roleId)
        {
            var currentProfileIdStr = HttpContext.Session.GetString("CurrentProfileId");
            if (string.IsNullOrEmpty(currentProfileIdStr))
            {
                return RedirectToAction("Profiles", "Account");
            }
            var profileId = int.Parse(currentProfileIdStr);

            var apiBase = _configuration["Api:BaseUrl"] ?? "http://localhost:5003";
            var client = _factory.CreateClient();

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await client.DeleteAsync($"{apiBase}/api/profiles/{profileId}/users/{userId}/roles/{roleId}");
            return RedirectToAction("ManageRoles", new { id = userId });
        }

        public IActionResult Manage()
        {
            var currentProfileIdStr = HttpContext.Session.GetString("CurrentProfileId");
            ViewBag.CurrentProfileId = currentProfileIdStr;
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using PermissionsModule.Web.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using PermissionsModule.Shared;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PermissionsModule.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiClient _apiClient;

        public AccountController(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Hardcoded demo credentials for local auth
                if (model.Email == "admin@example.com" && model.Password == "password")
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, "1"),
                        new Claim(ClaimTypes.Name, "Admin User"),
                        new Claim(ClaimTypes.Role, "Owner"),
                        new Claim("permission", "ManageUsers"),
                        new Claim("permission", "ManageRoles"),
                        new Claim("permission", "AssignRoles")
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    return Redirect(model.ReturnUrl ?? "/");
                }
                else if (model.Email == "agent@example.com" && model.Password == "agentpass")
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, "2"),
                        new Claim(ClaimTypes.Name, "Agent User"),
                        new Claim(ClaimTypes.Role, "Agent"),
                        new Claim("permission", "ManageUsers")
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    return Redirect(model.ReturnUrl ?? "/");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DemoLogin()
        {
            // Direct demo login for admin user
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "1"),
                new Claim(ClaimTypes.Name, "Admin User"),
                new Claim(ClaimTypes.Role, "Owner"),
                new Claim("permission", "ManageUsers"),
                new Claim("permission", "ManageRoles"),
                new Claim("permission", "AssignRoles")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return Redirect("/");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            return SignOut(new AuthenticationProperties { RedirectUri = "/" }, CookieAuthenticationDefaults.AuthenticationScheme);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profiles()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return BadRequest("User ID not found.");
            }

            var userId = int.Parse(userIdClaim.Value);
            // Assume ApiClient has GetUserProfilesAsync; for now, use GetUsersAsync and filter (extend later)
            var users = await _apiClient.GetUsersAsync();
            var currentUser = users.FirstOrDefault(u => u.Id == userId);
            var profiles = currentUser?.Profiles ?? new List<ProfileDto>();

            return View(profiles);
        }

        [Authorize]
        [HttpPost]
        public IActionResult SwitchProfile(int profileId)
        {
            // Validate profile belongs to user (simple check; extend with API call)
            HttpContext.Session.SetString("CurrentProfileId", profileId.ToString());
            TempData["Message"] = "Profile switched successfully.";

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}

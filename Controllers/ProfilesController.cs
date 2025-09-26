using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace PermissionsModule.Web.Controllers
{
    public class ProfilesController : Controller
    {
        public IActionResult Index()
        {
            // Demo: pretend user has two profiles
            var profiles = new List<(int id, string name)>{ (1, "Personal"), (2, "Acme Corp") };
            return View(profiles);
        }

        [HttpPost]
        public IActionResult Switch(int id)
        {
            HttpContext.Session.SetInt32("CurrentProfileId", id);
            return RedirectToAction("Index","Home");
        }
    }
}

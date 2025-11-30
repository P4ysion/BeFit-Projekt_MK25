using System.Diagnostics;
using BeFit.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace BeFit.Controllers
{
    public class HomeController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<IdentityUser> _userManager;

        public HomeController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Uruchom to raz: /Home/CreateAdmin
        public async Task<IActionResult> CreateAdmin()
        {
            // 1. Tworzenie roli Admin, jeœli nie istnieje
            if (!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // 2. Tworzenie u¿ytkownika admin@test.pl
            var user = await _userManager.FindByEmailAsync("admin@test.pl");
            if (user == null)
            {
                user = new IdentityUser { UserName = "admin@test.pl", Email = "admin@test.pl", EmailConfirmed = true };
                var result = await _userManager.CreateAsync(user, "Haslo123!"); // Przyk³adowe has³o
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Admin");
                    return Content("Utworzono konto admin@test.pl (has³o: Haslo123!) i nadano rolê Admin.");
                }
                else
                {
                    return Content("B³¹d tworzenia u¿ytkownika: " + string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
            else
            {
                // Jeœli u¿ytkownik ju¿ jest, upewnij siê, ¿e ma rolê
                if (!await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    await _userManager.AddToRoleAsync(user, "Admin");
                    return Content("U¿ytkownik ju¿ istnia³. Dodano mu rolê Admin.");
                }
            }

            return Content("Admin ju¿ istnieje i ma odpowiedni¹ rolê.");
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
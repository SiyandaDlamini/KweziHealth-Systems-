using System.Security.Claims;
using ESOP.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace ESOP.Controllers
{
    public class AccessController : Controller
    {
        // System Administrator credentials for Phase 1 authentication
        private const string AdminUsername = "admin";
        private const string AdminPassword = "admin123";

        /// Displays the Administrator Login page.
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Staff");
            }
            return View();
        }

        /// Processes Administrator login request and establishes authenticated session.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(SystemAdmin admin)
        {
            if (!ModelState.IsValid)
            {
                return View(admin);
            }

            // Authenticate credentials against SystemAdmin domain logic
            if (string.Equals(admin.Username, AdminUsername, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(admin.Password, AdminPassword))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, admin.Username),
                    new Claim(ClaimTypes.Role, "Administrator")
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
                };

                // Issue authentication cookie
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                // Set Session State flag
                HttpContext.Session.SetString("AdminUser", admin.Username);
                HttpContext.Session.SetString("IsAuthenticated", "true");

                return RedirectToAction("Index", "Staff");
            }

            ViewBag.ErrorMessage = "Invalid Username or Password. Please try again.";
            return View(admin);
        }

        /// Processes Administrator logout and clears active session.
        public async Task<IActionResult> Logout()
        {
            // Clear Authentication Cookie
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Clear Session state
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Access");
        }
    }
}

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using TMS.Models;

namespace TMS.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true) {
                string role = User.Claims.FirstOrDefault(c=>c.Type == ClaimTypes.Role)?.Value ?? "";
               return RedirectRoleBasedDashboard(role);
            }
            else{
                return View();
            }
        }
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index");
        }
        [Route("/unauthorized")]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [Authorize]
        public IActionResult Profile()
        {
            return View();
        }
        public IActionResult ForgotPassword() 
        {
            return View();
        }
 
        public IActionResult ResetPassword(string token) 
        {
            if (string.IsNullOrEmpty(token))
            {
                return NotFound("Invalid or missing token.");
            }
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        private IActionResult RedirectRoleBasedDashboard(string role)
        {
            if (role == Roles.Admin)
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (role ==Roles.ProjectManager)
            {
                return RedirectToAction("Index", "Pm");
            }
            else if (role == Roles.Developer)
            {
                return RedirectToAction("Index", "Dev");
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }
    }
}

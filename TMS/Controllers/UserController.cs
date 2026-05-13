using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TMS.Models;

namespace TMS.Controllers
{
    [Route("[controller]/[action]")]
    [Authorize(Roles = Roles.BusinessUser)]
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult GetTickets()
        {
            return View();
        }
        [Route("{projectName}")]
        public IActionResult ProjectDetails(string projectName)
        {
            ViewData["Title"] = projectName;
            return View();
        }
    }
}

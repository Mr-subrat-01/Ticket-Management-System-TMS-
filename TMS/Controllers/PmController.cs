using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using TMS.BAL;
using TMS.Models;

namespace TMS.Controllers
{
    [Route("[controller]/[action]")]
    [Authorize(Roles = Roles.ProjectManager)]
    public class PmController : Controller
    {
      
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Assign() {
            return View();
        }
        public IActionResult GetTickets() {
            return View();
        }
        [Route("{projectName}")]
        public IActionResult ProjectDetails(string projectName) {
            ViewData["Title"] = projectName;
            return View();
        }
    }
}

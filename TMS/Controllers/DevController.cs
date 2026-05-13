using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TMS.Models;

namespace TMS.Controllers
{
    [Route("[controller]/[action]")]
    [Authorize(Roles = Roles.Developer)]
    
    public class DevController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

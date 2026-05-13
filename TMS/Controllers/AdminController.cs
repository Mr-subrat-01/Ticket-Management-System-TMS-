using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TMS.BAL;
using TMS.Models;

namespace TMS.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    public class AdminController : Controller
    {
         private readonly IUserService _userService;
         public AdminController(IUserService userService)
         {
            _userService = userService;
         }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetUsers()
        {
            var roles = await _userService.GetRoles();
            ViewBag.Roles = new SelectList(roles,"Id","RoleName");
            return View();
        }     
        public async Task<IActionResult> GetProjects()
        {
            var projectManagers = await _userService.GetRoleBasedUser(Roles.ProjectManager);
            ViewBag.ProjectManagers = new SelectList(projectManagers, "UserId", "DisplayName");
            return View();
        }
        public IActionResult GetReports()
        {
            return View();
        }
        public IActionResult GetTickets()
        {
            return View();
        }
        public IActionResult GetCategories()
        {
             return View();
        }
        public IActionResult GetSubCategories()
        {
             return View();
        }
        public IActionResult GetGroups()
        {
             return View();
        }
    }
}

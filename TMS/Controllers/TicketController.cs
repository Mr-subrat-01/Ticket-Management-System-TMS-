using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMS.Models;

namespace TMS.Controllers
{
    [Route("[controller]/[action]")]
    [Authorize]
    public class TicketController : Controller
    {
        [Route("{ticketNumber}")]
        public IActionResult Index(string ticketNumber)
        {
            ViewData["Title"]=ticketNumber;
            return View();
        }
        [Authorize(Roles =$"{Roles.BusinessUser},{Roles.Developer}")]
        public IActionResult NewTicket()
        {
            return View();
        }
    }
}

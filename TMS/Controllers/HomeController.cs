using Microsoft.AspNetCore.Mvc;

namespace TMS.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Error(string msg)
        {
            ViewBag.ErrorMessage = msg;
            return View();
        }
    }

}

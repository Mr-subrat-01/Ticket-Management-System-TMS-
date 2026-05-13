using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace TMS.Controllers
{
    public class BaseController : ControllerBase
    {
        protected int CurrentUserId
        {
            get
            {
                var userId = User.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                return string.IsNullOrEmpty(userId) ? 0 : int.Parse(userId);
            }
        }
        protected string CurrentUserEmail
        {
            get
            {
                var email = User.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
                return string.IsNullOrEmpty(email) ? "" : email;
            }
        }
    }
}

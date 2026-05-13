using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using TMS.BAL;
using TMS.Models;

namespace TMS.Controllers.Api
{
    [Route("auth")]
    [Authorize]
    [ApiController]
    public class AuthApiController : BaseController
    {

        private readonly IUserService _userService;
        private readonly EmailService _emailService;
        public AuthApiController(IUserService userService,EmailService emailService)
        {
            _userService = userService;
            _emailService = emailService;
        }
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            if (model == null)
            {
                return BadRequest(new { success = false, message = "Invalid request" });
            }
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
            {
                return BadRequest(new { success = false, message = "Email and password are required" });
            }
            var user = await _userService.AuthenticateUserAsync(model.Email, model.Password);
            if (user == null)
            {
                return Unauthorized(new { success = false, message = "Invalid credentials" });
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName ?? ""),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Role, user.RoleName ?? "")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
            });

            string redirectUrl = "/";
            if (user.RoleName == Roles.Admin)
            {
                redirectUrl = Url.Action("Index", "Admin")!;
            }
            else if (user.RoleName == Roles.ProjectManager)
            {
                redirectUrl = Url.Action("Index", "Pm")!;
            }
            else if (user.RoleName == Roles.Developer)
            {
                redirectUrl = Url.Action("Index", "Dev")!;
            }
            else
            {
                redirectUrl = Url.Action("Index", "User")!;
            }

            return Ok(new { success = true, message = "Login successfull redirecting", redirect = redirectUrl });
        }
        [HttpGet("me")]
        public async Task<IActionResult> GetProfileDetails()
        {
            var user = await _userService.GetUserById(CurrentUserId,User.IsInRole(Roles.Admin));
            if (user == null)
            {
                return NotFound();
            }
            var userObject = new
            {
                id = user.Id,
                fullName = user.FullName,
                roleName = user.RoleName,
                phone = user.Phone,
                email = user.Email,
                createdAt=user.CreatedAt
            };
            return Ok(userObject);
        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdateProfile([FromBody]ProfileUpdateForm model)
        {
            if(CurrentUserId != model.UserId)
            {
                return Unauthorized();
            }
            var check = await _userService.GetUserById(CurrentUserId,User.IsInRole(Roles.Admin));
            if (check == null) {
                return NotFound();
            }
            int res = await _userService.UpdateProfile(model.FullName, model.Phone, model.UserId);
            if (res > 0)
            {
                return Ok(new { success = true, message = "Profile updated successfully" });
            }
            else
            {
                return BadRequest("Failed to update profile");
            }
        }
        [HttpPut("update-password")]
        public async Task<IActionResult> UpdatePassword([FromBody]PasswordUpdateForm model)
        {
            if(CurrentUserId != model.UserId)
            {
                return Unauthorized();
            }
            var check = await _userService.GetUserById(CurrentUserId,User.IsInRole(Roles.Admin));
            if (check == null) {
                return NotFound();
            }
            int res = await _userService.UpdatePassword(model.Password, model.UserId);
            if (res > 0)
            {
                return Ok(new { success = true, message = "Password updated successfully" });
            }
            else
            {
                return BadRequest("Failed to update password");
            }
        }

        [HttpPost("forgotpassword")]
        [AllowAnonymous]
        public async Task<IActionResult> SendResetLink(ForgotPassowrdRequest request)
        {
            if(request.Email == null)
            {
                return BadRequest("Invalid request");
            }
            var user = await _userService.GetUserByEmail(request.Email);
            if(user == null)
            {
                return BadRequest(new { success = false,message="No account found with this email!!" });
            }
            string token = GenerateToken(20);
            var reset_url = $"{Request.Scheme}://{Request.Host}/account/resetpassword?token={token}";
            int res = await _userService.UpdateResetToken(token, user.Id);
            var variables = new Dictionary<string, string>
            {
                {"UserName" , user.FullName},
                {"ResetUrl" ,reset_url}
            };
            _ = Task.Run(async () => {
                await _emailService.SendEmailAsync([user.Email], "Reset Password Request", "ResetLink", variables);
            });
            return Ok(new { success = true, message = "Reset link sent to your registered email please check it !!"});
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassowrd([FromBody]ResetPassowrdRequest form)
        {
            if(string.IsNullOrEmpty(form.NewPassword) || string.IsNullOrEmpty(form.Token))
            {
                return BadRequest(new { status = false, message = "Invalid request" });
            }
            var user = await _userService.GetUserByToken(form.Token);
          if(user == null)
            {
                return BadRequest(new { status = false, message = "User not found or token expired" });
            }
            bool isValidToken = VerifyToken(form.Token);
            if (!isValidToken)
            {
                return BadRequest(new { status = false, message = "Token is invalid or expired" });
            }
            int res = await _userService.UpdatePassword(form.NewPassword, user.Id);
            if (res > 0)
            {
                int res_token = await _userService.UpdateResetToken(null, user.Id);
                return Ok(new { success = true, message = "Password reset successful, You can now login !" });
            }
            else
            {
                return BadRequest(new { status = false, message = "Failed to update password" });
            }
        }
        private string GenerateToken(int validMins)
        {
            var expiry = DateTime.UtcNow.AddMinutes(validMins).Ticks;
            var random = Guid.NewGuid().ToString("N").Substring(0, 8);
            var comb = $"{expiry}:{random}";
            string token = Convert.ToBase64String(Encoding.UTF8.GetBytes(comb));
            return token;
        }


        private bool VerifyToken(string token)
        {
            var decoded =Encoding.UTF8.GetString(Convert.FromBase64String(token));
            var parts = decoded.Split(':');
            if (parts.Length < 2) return false;
            var expairy = new DateTime(long.Parse(parts[0]), DateTimeKind.Utc);
            return expairy > DateTime.UtcNow;
        }


    }
}

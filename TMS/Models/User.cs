using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TMS.Models
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [DisplayName("Remember Me")]
        public bool RememberMe { get; set; } = false;
    }
    public class ForgotPassowrdRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
    public class ResetPassowrdRequest
    {
        [Required]
        public string Token { get; set; } = string.Empty;
        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;
    }

    public class ProfileUpdateForm
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
    public class PasswordUpdateForm
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public string Password { get; set; } = string.Empty;
    }
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int RoleId { get; set; }  
        public int DeptId { get; set; }  
        public string DepartmentName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public int TotalCount { get; set; }

        [JsonIgnore]
        public string ResetToken { get; set; } = string.Empty;
        
    }

    public class UserForm
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public int DeptId { get; set; }
        public bool IsActive { get; set; }
    }
    public class UserViewModel
    {
        public IEnumerable<User> Users { get; set; } = new List<User>();
        public Pegination Pegination { get; set; } = new Pegination();
    }

    public class RoleUser
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string DisplayName => FullName +" ("+Email+")";
    }

    public class AssignUserViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; }= string.Empty;
    }
    
    public class AdminDashboardStats
    {
        public int TotalUsers { get; set; }
        public int TotalProjects { get; set; }
        public int TotalDevs { get; set; }
        public int TotalPMs { get; set; }
        public int TotalEndUsers { get; set; }
        public int TotalTickets { get; set; }
    }
}

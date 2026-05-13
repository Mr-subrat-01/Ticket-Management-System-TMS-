namespace TMS.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string ProjectManager = "Project Manager";
        public const string Developer = "Developer";
        public const string BusinessUser = "User";
    }

}

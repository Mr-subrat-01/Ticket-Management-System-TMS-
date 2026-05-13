using TMS.Models;

namespace TMS.BAL
{
    public interface IUserService
    {
        Task<User?> AuthenticateUserAsync(string email,string password);
        Task<IEnumerable<Role>> GetRoles();
        Task<UserViewModel> GetUsers(int page, int pageSize, string search_text);
        Task<int> InsertUser(UserForm user);
        Task<int> UpdateUser(UserForm user);
        Task<int> DeleteUser(int id);
        Task<int> CheckUserExist(string email, int exceptID = 0);
        Task<User?> GetUserById(int id, bool isAdmin = false);
        Task<User?> GetUserByEmail(string email);
        Task<IEnumerable<RoleUser>> GetRoleBasedUser(string role,int project_id=0);
        Task<List<RoleUser>> GetAllRoleBasedUser(string role,int project_id=0);
        Task<int> UpdateProfile(string fullname, string phone, int id);
        Task<int> UpdatePassword(string password, int id);
        Task<int> UpdateResetToken(string token, int userId);
        Task<User?> GetUserByToken(string token);
        Task<AdminDashboardStats?> GetAdminDashboardStats();
    }
}

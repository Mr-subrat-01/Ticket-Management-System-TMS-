using TMS.Models;

namespace TMS.DAL.Repositories
{
    public interface IUserRepository
    {
        Task<User?> LoginAsync(string email,string password);
        Task<IEnumerable<Role>> GetRolesAsync();
        Task<UserViewModel> GetUsersAsync(int page, int pageSize, string search_text);
        Task<int> InsertUserAsync(UserForm user);
        Task<int> UpdateUserAsync(UserForm user);
        Task<int> DeleteUserAsync(int id);
        Task<int> CheckUserExistAsync(string email,int exceptID = 0);
        Task<User?> GetUserByIdAsync(int id, bool isAdmin = false);
        Task<User?> GetUserByEmailAsync(string email);
        Task<IEnumerable<RoleUser>> GetRoleBasedUserAsync(string role,int project_id=0);
        Task<List<RoleUser>> GetAllRoleBasedUserAsync(string role,int project_id=0);
        Task<int> UpdateProfileAsync(string fullname, string phone, int id);
        Task<int> UpdatePasswordAsync(string password,int id);
        Task<int> UpdateResetTokenAsync(string token, int userId);
        Task<User?> GetUserByTokenAsync(string token);
        Task<AdminDashboardStats?> GetAdminDashboardStatsAsync();
    }
}

using TMS.DAL.Repositories;
using TMS.Models;

namespace TMS.BAL
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public  Task<User?> AuthenticateUserAsync(string email,string password)
        {
            return  _userRepository.LoginAsync(email,password);
        }
        public  Task<IEnumerable<Role>> GetRoles()
        {
           return  _userRepository.GetRolesAsync();
        }
        public  Task<UserViewModel> GetUsers(int page, int pageSize, string search_text)
        {
           return  _userRepository.GetUsersAsync(page,pageSize,search_text);
        }
        public  Task<int> CheckUserExist(string email, int exceptID = 0)
        {
            return  _userRepository.CheckUserExistAsync(email,exceptID);
        }
        public  Task<int> InsertUser(UserForm user)
        {
           return  _userRepository.InsertUserAsync(user);
        }
        public  Task<int> UpdateUser(UserForm user)
        {
            return  _userRepository.UpdateUserAsync(user);
        }
        public  Task<int> DeleteUser(int id)
        {
            return  _userRepository.DeleteUserAsync(id);
        }
        public  Task<User?> GetUserById(int id, bool isAdmin = false)
        {
            return  _userRepository.GetUserByIdAsync(id,isAdmin);
        }
        public Task<User?> GetUserByEmail(string email)
        {
            return _userRepository.GetUserByEmailAsync(email);
        }
        public Task<IEnumerable<RoleUser>> GetRoleBasedUser(string role,int project_id=0)
        {
            return _userRepository.GetRoleBasedUserAsync(role, project_id);
        }
        public Task<List<RoleUser>> GetAllRoleBasedUser(string role,int project_id=0)
        {
            return _userRepository.GetAllRoleBasedUserAsync(role, project_id);
        }
        public Task<int> UpdateProfile(string fullname, string phone, int id)
        {
            return _userRepository.UpdateProfileAsync(fullname, phone, id);
        }
        public Task<int> UpdatePassword(string password, int id)
        {
            return _userRepository.UpdatePasswordAsync(password, id);
        }
        public Task<int> UpdateResetToken(string token, int userId)
        {
            return _userRepository.UpdateResetTokenAsync(token, userId);
        }
        public Task<User?> GetUserByToken(string token)
        {
            return _userRepository.GetUserByTokenAsync(token);
        }
        public Task<AdminDashboardStats?> GetAdminDashboardStats()
        {
            return _userRepository.GetAdminDashboardStatsAsync();
        }
    }
}

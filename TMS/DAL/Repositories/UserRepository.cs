using Dapper;
using System.Data;
using TMS.Models;

namespace TMS.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        private readonly string sp_name;
        public UserRepository(AppDbContext context,IConfiguration configuration)
        {
            _context = context;
            sp_name = configuration["AppSettings:USER_SP"]!;
        }
        public async Task<IEnumerable<Role>> GetRolesAsync()
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "ROLES");
                var roles = await conn.QueryAsync<Role>(sp_name, parameters,commandType:CommandType.StoredProcedure);
                return roles;
            }
            catch (Exception ex) {
                throw new Exception("Unexpecte error occured", ex);
            }
        }

        public async Task<UserViewModel> GetUsersAsync(int page,int pageSize,string search_text)
        {
            try
            {
                using var conn = _context.Connect();
                var userList = new UserViewModel();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "SELECT");
                parameters.Add("@offset", ((page-1)*pageSize));
                parameters.Add("@pagesize", pageSize);
                parameters.Add("@search_text", search_text);
                var users = await conn.QueryAsync<User>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                if (users.Any())
                {
                    userList.Users = users;
                    userList.Pegination.TotalPages = (int)Math.Ceiling((decimal)users.FirstOrDefault()!.TotalCount/pageSize);
                    userList.Pegination.PageNumber = page;
                    userList.Pegination.PageSize= pageSize;
                    return userList;
                }
                return userList;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error occured,", ex);
            }
        }
        public async Task<int> CheckUserExistAsync(string email, int exceptID = 0)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "CHECK");
                parameters.Add("@id", exceptID);
                parameters.Add("@email", email);
                var users = await conn.QueryAsync<User>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                if (users.Any())
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpecte error occured", ex);
            }
        }
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "GET_BY_EMAIL");
            parameters.Add("@email", email);
            var user = await conn.QueryFirstOrDefaultAsync<User>(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return user;
        }
        public async Task<User?> GetUserByTokenAsync(string token)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "CHECK_TOKEN");
            parameters.Add("@reset_token", token);
            var user = await conn.QueryFirstOrDefaultAsync<User>(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return user;
        }
        public async Task<int> InsertUserAsync(UserForm user)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "INSERT");
                parameters.Add("@full_name", user.FullName);
                parameters.Add("@email", user.Email);
                parameters.Add("@phone", user.Phone);
                parameters.Add("@password", user.Password);
                parameters.Add("@role_id", user.RoleId);
                parameters.Add("@dept_id", user.DeptId);
                parameters.Add("@is_active", user.IsActive);
                int r = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return r;
            }catch(Exception ex)
            {
                throw new Exception("An error occcured,", ex);
            }
        }
        public async Task<int> UpdateUserAsync(UserForm user)
        {

            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "UPDATE");
                parameters.Add("@id", user.Id);
                parameters.Add("@full_name", user.FullName);
                parameters.Add("@email", user.Email);
                parameters.Add("@phone", user.Phone);
                parameters.Add("@password", user.Password);
                parameters.Add("@role_id", user.RoleId);
                parameters.Add("@dept_id", user.DeptId);
                parameters.Add("@is_active", user.IsActive);
                int r = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return r;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occcured,", ex);
            }
        }
      
        public async Task<int> DeleteUserAsync(int id)
        {
           
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "DELETE");
            parameters.Add("@id", id);
            int r = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return r;
        }
        public async Task<User?> LoginAsync(string email,string password)
        {
           
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action","LOGIN");
                parameters.Add("@email",email);
                parameters.Add("@password",password);
                var user = await conn.QueryFirstOrDefaultAsync<User>(sp_name, parameters,commandType:CommandType.StoredProcedure);
                return user;
          
        }
        public async Task<User?> GetUserByIdAsync(int id,bool isAdmin =false)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", isAdmin ? "ADMIN_PROFILE": "SELECT");
            parameters.Add("@id", id);
            var user = await conn.QueryFirstOrDefaultAsync<User>(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return user;
        }
        public async Task<IEnumerable<RoleUser>> GetRoleBasedUserAsync(string role, int project_id=0)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "ROLE_USER");
                parameters.Add("@role", role);
                parameters.Add("@project_id", project_id);
                var users = await conn.QueryAsync<RoleUser>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return users;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error occured,", ex);
            }
        }
        public async Task<List<RoleUser>> GetAllRoleBasedUserAsync(string role, int project_id = 0)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "ROLE_ALL_USER");
                parameters.Add("@role", role);
                parameters.Add("@project_id", project_id);
                var users = (await conn.QueryAsync<RoleUser>(sp_name, parameters, commandType: CommandType.StoredProcedure)).ToList();
                return users;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error occured,", ex);
            }
        }

        public async Task<int> UpdateProfileAsync(string fullname, string phone, int id)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "PROFILE_UPDATE");
            parameters.Add("@id", id);
            parameters.Add("@full_name", fullname);
            parameters.Add("@phone", phone);
            int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<int> UpdatePasswordAsync(string password, int id)
        {
         
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "PASSWORD_UPDATE");
            parameters.Add("@id", id);
            parameters.Add("@password", password);
            int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<int> UpdateResetTokenAsync(string token, int userId)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "UPDATE_TOKEN");
                parameters.Add("@id", userId);
                parameters.Add("@reset_token", token);
                int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch
            {
                throw;
            }
        }
        public async Task<AdminDashboardStats?> GetAdminDashboardStatsAsync()
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "DASHBOARD_STATS");
                var res = await conn.QueryFirstOrDefaultAsync<AdminDashboardStats>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error occured,", ex);
            }
        }
    }
}

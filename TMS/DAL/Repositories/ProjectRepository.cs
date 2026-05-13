using Dapper;
using System.Data;
using TMS.Models;

namespace TMS.DAL.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _context;
        private readonly string sp_name;
        private readonly string sp_bizuser;
        public ProjectRepository(AppDbContext context,IConfiguration configuration)
        {
            _context = context;
            sp_name = configuration["AppSettings:PROJECT_SP"]!;
            sp_bizuser = configuration["AppSettings:BIZ_USER_SP"]!;
        }

        public async Task<ProjectViewModel?> GetProjectByIdAsync(int id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@id", id);
                parameters.Add("@action", "SELECT");
                var project = await conn.QueryFirstOrDefaultAsync<ProjectViewModel>(sp_name,parameters,commandType:CommandType.StoredProcedure);
                return project;
            }
            catch (Exception ex) {
                throw new Exception("An error occured", ex);
            }
        }

        public async Task<ProjectViewModel?> GetProjectByNameAsync(string name, int excludeId = 0)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "CHECK");
                parameters.Add("@project_name", name);
                parameters.Add("@id", excludeId);
                var project = await conn.QueryFirstOrDefaultAsync<ProjectViewModel>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return project;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }

        public async Task<IEnumerable<ProjectViewModel>> GetProjectsAsync()
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "SELECT");
                var projects = await conn.QueryAsync<ProjectViewModel>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return projects;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }

        public async Task<int> InsertProjectAsync(ProjectForm project)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "INSERT");
                parameters.Add("@project_name", project.ProjectName);
                parameters.Add("@description", project.Description);
                parameters.Add("@pm_id", project.PmId);
                int r = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return r;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }

        public async Task<int> UpdateProjectAsync(ProjectForm project)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "UPDATE");
                parameters.Add("@id", project.Id);
                parameters.Add("@project_name", project.ProjectName);
                parameters.Add("@description", project.Description);
                parameters.Add("@pm_id", project.PmId);
                int r = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return r;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<int> DeleteProjectAsync(int id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "DELETE");
                parameters.Add("@id", id);
                int r = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return r;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
       public async Task<IEnumerable<ProjectViewStats>> GetProjectViewStatsAsync(int id)
       {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "FETCH_P");
                parameters.Add("@pm_id", id);
                var res = await conn.QueryAsync<ProjectViewStats>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<ProjectViewStats?> GetProjectViewStatsByNameAsync(string name, int id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "FETCH_P");
                parameters.Add("@project_name", name);
                parameters.Add("@pm_id", id);
                var res = await conn.QueryFirstOrDefaultAsync<ProjectViewStats>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<int> AssignProjectToUsersAsync(int project_id, List<int> user_ids)
        {
            try
            {
                var dt = new DataTable();
                dt.Columns.Add("user_id",typeof(int));
                foreach (int user_id in user_ids)
                {
                    dt.Rows.Add(user_id);
                }
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "PROJ_ASSIGN");
                parameters.Add("@id", project_id);
                parameters.Add("@UserIds", dt.AsTableValuedParameter("UserIdList"));
                int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error occured,", ex);
            }
        }
        public async Task<IEnumerable<AssignUserViewModel>> GetAssignUsersAsync(int project_id, string role)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "SELECT_A");
                parameters.Add("@id", project_id);
                parameters.Add("@role", role);
                var res = await conn.QueryAsync<AssignUserViewModel>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error occured,", ex);
            }
        }
        public async Task<int> RemoveAssignUserAsync(int project_id, int user_id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "PROJ_UNASSIGN");
                parameters.Add("@id", project_id);
                parameters.Add("@user_id", user_id);
                int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error occured,", ex);
            }
        }

        public async Task<IEnumerable<ProjectViewStats>> GetProjectsForBusinessUserAsync(int user_id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "FETCH_BIZUSER_PROJECT");
                parameters.Add("@user_id", user_id);
                var res = await conn.QueryAsync<ProjectViewStats>(sp_bizuser, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error occured,", ex);
            }
        }
        public async Task<ProjectViewStats?> GetProjectViewStatsByNameForBusinessUserAsync(string name, int id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "FETCH_BIZUSER_PROJECT");
                parameters.Add("@project_name", name);
                parameters.Add("@user_id", id);
                var res = await conn.QueryFirstOrDefaultAsync<ProjectViewStats>(sp_bizuser, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
     
    }
}

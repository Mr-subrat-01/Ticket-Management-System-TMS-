using Dapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Data;
using TMS.Models;

namespace TMS.DAL.Repositories
{
    public class ProjectConfigurationRepository : IProjectConfigurationRepository
    {
        private readonly AppDbContext _context;
        private readonly string sp_name;
        public ProjectConfigurationRepository(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            sp_name = configuration["AppSettings:PROJECT_CONFIG_SP"]!;
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "GET_CAT");
                var categories = await conn.QueryAsync<Category>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return categories;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpecte error occured", ex);
            }
        }
        public async Task<IEnumerable<SubCategory>> GetSubCategoriesAsync()
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "GET_SUB_CAT");
                var subCategories = await conn.QueryAsync<SubCategory>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return subCategories;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpecte error occured", ex);
            }
        }
        public async Task<IEnumerable<SubCategory>> GetActiveSubCategoriesByCatIdAsync(int id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "GET_SUB_CAT_BY_CAT");
                parameters.Add("@id", id);
                var subCategories = await conn.QueryAsync<SubCategory>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return subCategories;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpecte error occured", ex);
            }
        }
        public async Task<IEnumerable<AssignmentGroup>> GetAssignmentGroupsAsync()
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "GET_GROUP");
                var res = await conn.QueryAsync<AssignmentGroup>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpecte error occured", ex);
            }
        }
        public async Task<IEnumerable<AssignmentGroup>> GetActiveAssignmentGroupsAsync()
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "GET_ACTIVE_GROUP");
                var res = await conn.QueryAsync<AssignmentGroup>(sp_name, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpecte error occured", ex);
            }
        }

        public async Task<int> AddCategoryAsync(CategoryForm form)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "ADD_CAT");
            parameters.Add("@name", form.Name);
            parameters.Add("@description", form.Description);
            parameters.Add("@is_active", form.IsActive);
            int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<int> UpdateCategoryAsync(CategoryForm form)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "UPDATE_CAT");
            parameters.Add("@cat_id", form.Id);
            parameters.Add("@name", form.Name);
            parameters.Add("@description", form.Description);
            parameters.Add("@is_active", form.IsActive);
            int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "GET_S_CAT");
            parameters.Add("@cat_id", id);
            var categories = await conn.QueryFirstOrDefaultAsync<Category?>(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return categories;
        }
        public async Task<int> DeleteCategoryAsync(int id)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "DELETE_CAT");
            parameters.Add("@cat_id", id);
            int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<int> AddSubCategoryAsync(SubCategoryForm form)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "ADD_SUB_CAT");
            parameters.Add("@name", form.Name);
            parameters.Add("@description", form.Description);
            parameters.Add("@is_active", form.IsActive);
            parameters.Add("@cat_id", form.CategoryId);
            int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<int> UpdateSubCategoryAsync(SubCategoryForm form)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "UPDATE_SUB_CAT");
            parameters.Add("@sub_cat_id", form.Id);
            parameters.Add("@name", form.Name);
            parameters.Add("@description", form.Description);
            parameters.Add("@is_active", form.IsActive);
            parameters.Add("@cat_id", form.CategoryId);
            int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<SubCategory?> GetSubCategoryByIdAsync(int id)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "GET_S_SUB_CAT");
            parameters.Add("@sub_cat_id", id);
            var categories = await conn.QueryFirstOrDefaultAsync<SubCategory?>(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return categories;
        }
        public async Task<int> DeleteSubCategoryAsync(int id)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "DELETE_SUB_CAT");
            parameters.Add("@sub_cat_id", id);
            int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<int> AddAssignmentGroupsAsync(AssignmentGroupForm form)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "ADD_GROUP");
            parameters.Add("@name", form.Name);
            parameters.Add("@is_active", form.IsActive);
            int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<int> UpdateAssignmentGroupsAsync(AssignmentGroupForm form)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "UPDATE_GROUP");
            parameters.Add("@id", form.Id);
            parameters.Add("@name", form.Name);
            parameters.Add("@is_active", form.IsActive);
            int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<AssignmentGroup?> GetAssignmentGroupsByIdAsync(int id)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "GET_S_GROUP");
            parameters.Add("@id", id);
            var res = await conn.QueryFirstOrDefaultAsync<AssignmentGroup?>(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<int> DeleteAssignmentGroupsAsync(int id)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "DELETE_GROUP");
            parameters.Add("@id", id);
            int res = await conn.ExecuteAsync(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }

        public async Task<IEnumerable<IssueType>> GetIssueTypesAsync()
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "GET_ISSUE_TYPE");
            var res = await conn.QueryAsync<IssueType>(sp_name, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        
    }
}

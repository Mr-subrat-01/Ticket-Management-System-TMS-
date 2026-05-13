using TMS.Models;

namespace TMS.DAL.Repositories
{
    public interface IProjectConfigurationRepository
    {
        Task<IEnumerable<Category>> GetCategoriesAsync();
        Task<int> AddCategoryAsync(CategoryForm form);
        Task<int> UpdateCategoryAsync(CategoryForm form);
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<int> DeleteCategoryAsync(int id);

        Task<IEnumerable<SubCategory>> GetSubCategoriesAsync();
        Task<IEnumerable<SubCategory>> GetActiveSubCategoriesByCatIdAsync(int id);

        Task<int> AddSubCategoryAsync(SubCategoryForm form);
        Task<int> UpdateSubCategoryAsync(SubCategoryForm form);
        Task<SubCategory?> GetSubCategoryByIdAsync(int id);
        Task<int> DeleteSubCategoryAsync(int id);

        Task<IEnumerable<AssignmentGroup>> GetAssignmentGroupsAsync();
        Task<IEnumerable<AssignmentGroup>> GetActiveAssignmentGroupsAsync();
        Task<int> AddAssignmentGroupsAsync(AssignmentGroupForm form);
        Task<int> UpdateAssignmentGroupsAsync(AssignmentGroupForm form);
        Task<AssignmentGroup?> GetAssignmentGroupsByIdAsync(int id);
        Task<int> DeleteAssignmentGroupsAsync(int id);

        Task<IEnumerable<IssueType>> GetIssueTypesAsync();
        
    }
}
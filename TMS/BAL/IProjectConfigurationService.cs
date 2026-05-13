using TMS.Models;

namespace TMS.BAL
{
    public interface IProjectConfigurationService
    {
        Task<IEnumerable<Category>> GetCategories();
        Task<int> AddCategory(CategoryForm form);
        Task<int> UpdateCategory(CategoryForm form);
        Task<Category?> GetCategoryById(int id);
        Task<int> DeleteCategory(int id);

        Task<IEnumerable<SubCategory>> GetSubCategories();
        Task<IEnumerable<SubCategory>> GetActiveSubCategoriesByCatId(int id);
        Task<int> AddSubCategory(SubCategoryForm form);
        Task<int> UpdateSubCategory(SubCategoryForm form);
        Task<SubCategory?> GetSubCategoryById(int id);
        Task<int> DeleteSubCategory(int id);

        Task<IEnumerable<AssignmentGroup>> GetAssignmentGroups();
        Task<IEnumerable<AssignmentGroup>> GetActiveAssignmentGroups();
        Task<int> AddAssignmentGroup(AssignmentGroupForm form);
        Task<int> UpdateAssignmentGroup(AssignmentGroupForm form);
        Task<AssignmentGroup?> GetAssignmentGroupById(int id);
        Task<int> DeleteAssignmentGroup(int id);

        Task<IEnumerable<IssueType>> GetIssueTypes();
    }
}

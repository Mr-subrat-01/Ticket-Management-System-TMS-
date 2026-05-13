using TMS.DAL.Repositories;
using TMS.Models;

namespace TMS.BAL
{
    public class ProjectConfigurationService : IProjectConfigurationService
    {
        private readonly IProjectConfigurationRepository _projectConfigurationRepository;
        public ProjectConfigurationService(IProjectConfigurationRepository projectConfigurationRepository)
        {
            _projectConfigurationRepository = projectConfigurationRepository;
        }
        public Task<IEnumerable<Category>> GetCategories()
        {
            return _projectConfigurationRepository.GetCategoriesAsync();
        }
        public Task<IEnumerable<SubCategory>> GetSubCategories()
        {
            return _projectConfigurationRepository.GetSubCategoriesAsync();
        }
        public Task<IEnumerable<SubCategory>> GetActiveSubCategoriesByCatId(int id)
        {
            return _projectConfigurationRepository.GetActiveSubCategoriesByCatIdAsync(id);
        }
        public Task<IEnumerable<AssignmentGroup>> GetAssignmentGroups()
        {
            return _projectConfigurationRepository.GetAssignmentGroupsAsync();
        }
        public Task<IEnumerable<AssignmentGroup>> GetActiveAssignmentGroups()
        {
            return _projectConfigurationRepository.GetActiveAssignmentGroupsAsync();
        }
        public Task<int> AddAssignmentGroup(AssignmentGroupForm form)
        {
            return _projectConfigurationRepository.AddAssignmentGroupsAsync(form);
        }

        public Task<int> UpdateAssignmentGroup(AssignmentGroupForm form)
        {
            return _projectConfigurationRepository.UpdateAssignmentGroupsAsync(form);
        }

        public Task<AssignmentGroup?> GetAssignmentGroupById(int id)
        {
            return _projectConfigurationRepository.GetAssignmentGroupsByIdAsync(id);
        }

        public Task<int> DeleteAssignmentGroup(int id)
        {
            return _projectConfigurationRepository.DeleteAssignmentGroupsAsync(id);
        }

        public Task<int> AddCategory(CategoryForm form)
        {
            return _projectConfigurationRepository.AddCategoryAsync(form);
        }
        public Task<int> UpdateCategory(CategoryForm form)
        {
            return _projectConfigurationRepository.UpdateCategoryAsync(form);
        }
        public Task<Category?> GetCategoryById(int id)
        {
            return _projectConfigurationRepository.GetCategoryByIdAsync(id);
        }
        public Task<int> DeleteCategory(int id)
        {
            return _projectConfigurationRepository.DeleteCategoryAsync(id);
        }
        public Task<int> AddSubCategory(SubCategoryForm form)
        {
            return _projectConfigurationRepository.AddSubCategoryAsync(form);
        }
        public Task<int> UpdateSubCategory(SubCategoryForm form)
        {
            return _projectConfigurationRepository.UpdateSubCategoryAsync(form);
        }
        public Task<SubCategory?> GetSubCategoryById(int id)
        {
            return _projectConfigurationRepository.GetSubCategoryByIdAsync(id);
        }
        public Task<int> DeleteSubCategory(int id)
        {
            return _projectConfigurationRepository.DeleteSubCategoryAsync(id);
        }
        public Task<IEnumerable<IssueType>> GetIssueTypes()
        {
            return _projectConfigurationRepository.GetIssueTypesAsync();
        }
    }
}

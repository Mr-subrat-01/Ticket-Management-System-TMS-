using TMS.Models;

namespace TMS.DAL.Repositories
{
    public interface IProjectRepository
    {
        Task<IEnumerable<ProjectViewModel>> GetProjectsAsync();
        Task<ProjectViewModel?> GetProjectByNameAsync(string name, int excludeId=0);
        Task<ProjectViewModel?> GetProjectByIdAsync(int id);
        Task<int> InsertProjectAsync(ProjectForm project);
        Task<int> UpdateProjectAsync(ProjectForm project);
        Task<int> DeleteProjectAsync(int id);
        Task<IEnumerable<ProjectViewStats>> GetProjectViewStatsAsync(int id);
        Task<ProjectViewStats?> GetProjectViewStatsByNameAsync(string name,int id);
        Task<int> AssignProjectToUsersAsync(int project_id,List<int> user_ids);
        Task<IEnumerable<AssignUserViewModel>> GetAssignUsersAsync(int project_id, string role);
        Task<int> RemoveAssignUserAsync(int project_id,int user_id);


        // Business User 
        Task<IEnumerable<ProjectViewStats>> GetProjectsForBusinessUserAsync(int user_id);
        Task<ProjectViewStats?> GetProjectViewStatsByNameForBusinessUserAsync(string name,int id);
       
    }
}

using TMS.Models;

namespace TMS.BAL
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectViewModel>> GetProjects();
        Task<ProjectViewModel?> GetProjectByName(string name,int excludeId=0);
        Task<ProjectViewModel?> GetProjectById(int id);
        Task<int> InsertProject(ProjectForm project);
        Task<int> UpdateProject(ProjectForm project);
        Task<int> DeleteProject(int id);
        Task<IEnumerable<ProjectViewStats>> GetProjectViewStats(int id);
        Task<ProjectViewStats?> GetProjectViewStatsByName(string name,int id);
        Task<int> AssignProjectToUsers(int project_id, List<int> user_ids);
        Task<IEnumerable<AssignUserViewModel>> GetAssignUsers(int project_id, string role);
        Task<int> RemoveAssignUser(int project_id, int user_id);

        // Business user
        Task<IEnumerable<ProjectViewStats>> GetProjectsForBusinessUser(int user_id);
        Task<ProjectViewStats?> GetProjectViewStatsByNameForBusinessUser(string name, int id);
     
    }
}

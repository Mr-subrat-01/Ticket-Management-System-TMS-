using TMS.DAL.Repositories;
using TMS.Models;

namespace TMS.BAL
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }
        public  Task<IEnumerable<ProjectViewModel>> GetProjects()
        {
           return _projectRepository.GetProjectsAsync();
        }
        public  Task<int> InsertProject(ProjectForm project)
        {
            return _projectRepository.InsertProjectAsync(project);
        }
        public Task<int> UpdateProject(ProjectForm project)
        {
            return _projectRepository.UpdateProjectAsync(project);
        }
        public  Task<int> DeleteProject(int id)
        {
            return _projectRepository.DeleteProjectAsync(id);
        }
        public Task<ProjectViewModel?> GetProjectById(int id)
        {
           return _projectRepository.GetProjectByIdAsync(id);
        }
        public Task<ProjectViewModel?> GetProjectByName(string name, int excludeId=0)
        {
            return _projectRepository.GetProjectByNameAsync(name,excludeId);
        }
        public Task<IEnumerable<ProjectViewStats>> GetProjectViewStats(int id)
        {
            return _projectRepository.GetProjectViewStatsAsync(id);
        }
        public Task<ProjectViewStats?> GetProjectViewStatsByName(string name, int id)
        {
            return _projectRepository.GetProjectViewStatsByNameAsync(name,id);
        }
        public Task<int> AssignProjectToUsers(int project_id, List<int> user_ids)
        {
            return _projectRepository.AssignProjectToUsersAsync(project_id,user_ids);
        }
        public Task<IEnumerable<AssignUserViewModel>> GetAssignUsers(int project_id, string role)
        {
            return _projectRepository.GetAssignUsersAsync(project_id,role);
        }
        public Task<int> RemoveAssignUser(int project_id, int user_id)
        {
            return _projectRepository.RemoveAssignUserAsync(project_id,user_id);
        }
        public Task<IEnumerable<ProjectViewStats>> GetProjectsForBusinessUser(int user_id)
        {
            return _projectRepository.GetProjectsForBusinessUserAsync(user_id);
        }
        public Task<ProjectViewStats?> GetProjectViewStatsByNameForBusinessUser(string name, int id)
        {
            return _projectRepository.GetProjectViewStatsByNameForBusinessUserAsync(name,id);
        }
       
    }
}

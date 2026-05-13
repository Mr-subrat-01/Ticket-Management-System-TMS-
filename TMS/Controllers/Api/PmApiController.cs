using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using TMS.BAL;
using TMS.Models;

namespace TMS.Controllers.Api
{
    [Authorize(Roles =Roles.ProjectManager)]
    [Route("pm")]
    [ApiController]
    public class PmApiController : BaseController
    {
        private readonly IProjectService _projectService;
        private readonly IUserService _userService;
        private readonly ITicketService _ticketService;

        public PmApiController(IProjectService projectService, IUserService userService, ITicketService ticketService)
        {
            _projectService = projectService;
            _userService = userService;
            _ticketService = ticketService;
        }
        [HttpGet]
        [Route("projects")]
        public async Task<IActionResult> FetchProjects()
        {
            var projects = await _projectService.GetProjectViewStats(CurrentUserId);
            return Ok(projects);
        }
        [HttpGet]
        [Route("getProjectByName/{projectName}")]
        public async Task<IActionResult> FetchProjectByName(string projectName)
        {
            var project = await _projectService.GetProjectViewStatsByName(projectName,CurrentUserId);
            return Ok(project);
        }
        [HttpGet]
        [Route("getUsers/{type:int}/{project_id:int}")]
        public async Task<IActionResult> FetchUsers(int type,int project_id)
        {
            var  users = await _userService.GetRoleBasedUser(type == 1 ? Roles.Developer : Roles.BusinessUser, project_id);
            return Ok(users);
        }

        [HttpPost]
        [Route("assign-project")]
        public async Task<IActionResult> AssignProjectToUsers([FromBody]ProjectAssignForm form)
        {
            if(form == null)
            {
                return BadRequest("Invalid data");
            }
            else
            {
                int res= await _projectService.AssignProjectToUsers(form.ProjectId, form.UserIds);
                if (res > 0)
                {
                    return Ok(new { success = true, message = "Assigned successfully" });
                }
                else
                {
                    return BadRequest("Failed to assign");
                }
            }
        }

        [HttpGet]
        [Route("assign-users/{project_id:int}")]
        public async Task<IActionResult> GetAssignUsers(int project_id)
        {
            if(project_id == 0)
            {
                return BadRequest("Invalid request");
            }
            else
            {
                var devUsers = await _projectService.GetAssignUsers(project_id, Roles.Developer);
                var bizUsers = await _projectService.GetAssignUsers(project_id, Roles.BusinessUser);
                return Ok(new {success=true,dev_users=devUsers, biz_users=bizUsers});
            }
        }
        [HttpDelete]
        [Route("remove-assign-user/{project_id:int}/{user_id:int}")]
        public async Task<IActionResult> RemoveAssignUser(int project_id,int user_id)
        {
            if(project_id == 0 || user_id ==  0)
            {
                return BadRequest("Invalid request");
            }
            else
            {
                int res = await _projectService.RemoveAssignUser(project_id, user_id);
                if (res > 0)
                {
                    return Ok(new {success=true,message="Unassigned successfully.."});
                }
                else
                {
                    return BadRequest("Failed to unassign user");
                }
            }
        }
        [HttpGet("tickets")]
        public async Task<IActionResult> GetTickets()
        {
            var res = await _ticketService.GetTicketListForDevOrPm(CurrentUserId,false);
            return Ok(res);
        }
    }
}

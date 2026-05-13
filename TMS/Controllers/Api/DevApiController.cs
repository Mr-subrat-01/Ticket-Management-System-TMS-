using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMS.BAL;
using TMS.Models;

namespace TMS.Controllers.Api
{
    [Authorize]
    [Route("dev")]
    [ApiController]
    public class DevApiController : BaseController
    {
        private readonly ITicketService _ticketService;
        private readonly EmailService _emailService;
        private readonly IUserService _userService;
        public DevApiController(ITicketService ticketService,EmailService emailService, IUserService userService)
        {
            _ticketService = ticketService;
            _emailService = emailService;
            _userService = userService;
        }
        [HttpGet("tickets")]
        [Authorize(Roles=Roles.Developer)]
        public async Task<IActionResult> GetTickets()
        {
            var res = await _ticketService.GetTicketListForDevOrPm(CurrentUserId,true);
            return Ok(res);
        }
       
        [Authorize(Roles=Roles.Developer)]
        [HttpPost("tickets/{ticket_number}")]
        public async Task<IActionResult> AssignTicket(string ticket_number)
        {
            int res = await _ticketService.AssignTicketToDev(ticket_number,CurrentUserId);
            if (res > 0)
            {
                return Ok(new { success = true , message="Ticket assigned successfully"});
            }
            else
            {
                return BadRequest("Failed to assign");
            }
        }
        [Authorize(Roles=Roles.Developer)]
        [HttpPost("ticket-done")]
        public async Task<IActionResult> MarkComplete([FromBody]TicketCompleteForm form)
        {
            var ticket = await _ticketService.GetTicketDetails(CurrentUserId, form.TicketNumber);
      
            if (ticket == null || ticket.AssignedTo != CurrentUserId || !string.IsNullOrEmpty(ticket.ResolutionTime))
                return Forbid();

            int res = await _ticketService.MarkAsCompleteTicket(form);
            if (res > 0)
            {
                var ticket_url = $"{Request.Scheme}://{Request.Host}/ticket/index/{ticket.TicketNumber}";
                var emails = await _ticketService.GetAdminDevPmEmails(ticket.ProjectId);
                emails.Add(ticket.CreatedByEmail);
                var variables = new Dictionary<string, string>()
                {
                    {"ProjectName",ticket.ProjectName },
                    {"TicketId",ticket.TicketNumber },
                    { "Title", ticket.Title },
                    { "ResolvedBy", User.Identity?.Name ?? ticket.AssignedToName ?? "Developer" },
                    { "TimeTaken", form.TimeTaken },
                    { "TicketUrl", ticket_url }
                };
                _ = Task.Run(async () =>
                {
                    await _emailService.SendEmailAsync(emails,$"[{ticket.Priority}] Ticket Resolved - #{ticket.TicketNumber}: {ticket.Title}","TicketResolved",variables);
                });
                return Ok(new { success = true, message = "Ticket marked successfully" });
            }
            else
            {
                return BadRequest("Failed to mark");
            }
        }
        [HttpPost("request-closure")]
        [Authorize(Roles=Roles.Developer)]
        public async Task<IActionResult> RequestClosure([FromBody]TicketClosureRequestForm form)
        {
            var ticket = await _ticketService.GetTicketDetails(CurrentUserId, form.TicketNumber);

            if (ticket == null || ticket.AssignedTo != CurrentUserId)
                return Forbid();

            int res = await _ticketService.RequestClosureTicket(form, CurrentUserId);
            if (res > 0)
            {
                var ticket_url = $"{Request.Scheme}://{Request.Host}/ticket/index/{ticket.TicketNumber}";
                var variables = new Dictionary<string, string>()
                {
                    {"ProjectName", ticket.ProjectName},
                    {"TicketId", ticket.TicketNumber},
                    {"Title", ticket.Title},
                    {"TimeTaken", form.TimeTaken},
                    {"RootCause", form.RootCauseAnalysis},
                    {"TicketUrl", ticket_url}
                };
                _ = Task.Run(async () =>
                {
                    await _emailService.SendEmailAsync(new List<string> { ticket.CreatedByEmail }, $"[{ticket.Priority}] Ticket Closure Requested - #{ticket.TicketNumber}: {ticket.Title}", "TicketClosureRequest", variables);
                });
                return Ok(new { success = true, message = "Closure request sent to requester" });
            }
            else
            {
                return BadRequest("Failed to send closure request");
            }
        }
        [HttpGet("{id:int}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.ProjectManager},{Roles.Developer}")]
        public async Task<IActionResult> FetchDevs(int id)
        {
            var users = await _userService.GetAllRoleBasedUser(Roles.Developer, id);
            var filteredUsers = users.Where(u => !u.Email.Equals(CurrentUserEmail,StringComparison.OrdinalIgnoreCase)).ToList();
            return Ok(filteredUsers);
        }
        [HttpGet("business-users/{id:int}")]
        [Authorize(Roles=Roles.Developer)]
        public async Task<IActionResult> FetchUsers(int id)
        {
            var users = await _userService.GetAllRoleBasedUser(Roles.BusinessUser, id);
            return Ok(users);
        }
        [Authorize(Roles=Roles.Developer)]
        [HttpPost("tickets-reassign")]
        public async Task<IActionResult> ReAssignTicket(TicketReassignForm form)
        {
            var ticket = await _ticketService.GetTicketDetails(CurrentUserId, form.TicketNumber);
            if(ticket == null || ticket.AssignedTo != CurrentUserId || (ticket.Status != "In Progress" && ticket.Status != "Re-Opened"))
                return Forbid();
            var res = await _ticketService.ReAssignTicketToDev(form,CurrentUserId);
            if (res != null)
            {
                string tkt_url = $"{Request.Scheme}://{Request.Host}/ticket/index/{res.TicketId}";
                var varibels = new Dictionary<string, string>
                {
                    { "ProjectName", res.ProjectName },
                    { "TicketId", res.TicketId},
                    { "Title", res.Title },
                    { "UserName", res.UserName },
                    { "AssignerName", res.AssignerName},
                    { "Priority", res.Priority},
                    { "TicketUrl", tkt_url},
                };

                _ = Task.Run(async () =>
                {
                    await _emailService.SendEmailAsync([res.DevEmail],$"[{res.Priority}] Ticket Assigned - #{res.TicketId}: {res.Title}","TicketReAssigned",varibels);
                });
                return Ok(new { success = true, message = "Ticket re-assigned successfully" });
            }
            else
            {
                return BadRequest("Failed to assign");
            }
        }
        [Authorize(Roles = $"{Roles.Admin},{Roles.ProjectManager}")]
        [HttpPost("tickets-assign-force")]
        public async Task<IActionResult> AssignTicket(TicketAssignForm form)
        {
            var ticket = await _ticketService.GetTicketDetails(CurrentUserId, form.TicketNumber,isAdmin:true);
            if (ticket == null || ticket.Status == "Closed" || ticket.Status == "Resolved")
                return Forbid();
            var gform = new TicketReassignForm
            {
                TicketNumber = form.TicketNumber,
                TimeTaken = null,
                RootCauseAnalysis = form.RootCauseAnalysis,
                DeveloperId = form.DeveloperId
            };

            var res = await _ticketService.ReAssignTicketToDev(gform,CurrentUserId);
            if (res != null)
            {
                string tkt_url = $"{Request.Scheme}://{Request.Host}/ticket/index/{res.TicketId}";
                var varibels = new Dictionary<string, string>
                {
                    { "ProjectName", res.ProjectName },
                    { "TicketId", res.TicketId},
                    { "Title", res.Title },
                    { "UserName", res.UserName },
                    { "AssignerName", res.AssignerName},
                    { "Priority", res.Priority},
                    { "TicketUrl", tkt_url},
                };

                _ = Task.Run(async () =>
                {
                    await _emailService.SendEmailAsync([res.DevEmail],$"[{res.Priority}] Ticket Assigned - #{res.TicketId}: {res.Title}","TicketReAssigned",varibels);
                });
                return Ok(new { success = true, message = "Ticket assigned successfully" });
            }
            else
            {
                return BadRequest("Failed to assign");
            }
        }
    }
}

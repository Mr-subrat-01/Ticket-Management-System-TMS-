using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMS.BAL;
using TMS.Models;

namespace TMS.Controllers.Api
{
    [Authorize(Roles = Roles.BusinessUser)]
    [Route("user")]
    [ApiController]
    public class UserApiController : BaseController
    {
        private readonly IProjectService _projectService;
        private readonly ITicketService _ticketService;
        private readonly EmailService _emailService;
        public UserApiController(IProjectService projectService, ITicketService ticketService, EmailService emailService)
        {
            _projectService = projectService;
            _ticketService = ticketService;
            _emailService = emailService;
        }
       
        [HttpGet("projects")]
        public async Task<IActionResult> GetProjects()
        {
            var projects = await _projectService.GetProjectsForBusinessUser(CurrentUserId);
            return Ok(projects);
        }
        [HttpGet("getProjectByName/{projectName}")]
        public async Task<IActionResult> FetchProjectByName(string projectName)
        {
            var project = await _projectService.GetProjectViewStatsByNameForBusinessUser(projectName, CurrentUserId);
            return Ok(project);
        }
        [HttpGet("tickets")]
        public async Task<IActionResult> GetTickets()
        {
            var res = await _ticketService.GetTicketList(CurrentUserId);
            return Ok(res);
        }
        [HttpPost("tickets/confirm-closure")]
        public async Task<IActionResult> ConfirmClosure([FromBody] TicketClosureConfirmForm form)
        {
            int res = await _ticketService.SetClosureConfirmation(form, CurrentUserId);
            if (res <= 0)
                return BadRequest(form.IsConfirmed ? "Failed to confirm closure" : "Failed to record rejection");

            var ticket = await _ticketService.GetTicketDetails(CurrentUserId, form.TicketNumber);
            if (ticket == null)
                return NotFound();
            var ticket_url = $"{Request.Scheme}://{Request.Host}/ticket/index/{ticket.TicketNumber}";

            if (form.IsConfirmed)
            {
                var emails = await _ticketService.GetAdminDevPmEmails(ticket.ProjectId);
                var variables = new Dictionary<string, string>()
                {
                    {"ProjectName", ticket.ProjectName},
                    {"TicketId", ticket.TicketNumber},
                    {"Title", ticket.Title},
                    {"ClosureNote", form.ClosureNote},
                    {"ConfirmedBy", User.Identity?.Name ?? "Requester" },
                    { "TicketUrl", ticket_url }
                };
                _ = Task.Run(async () =>
                {
                    await _emailService.SendEmailAsync(emails, $"[{ticket.Priority}] Ticket Closure Confirmed - #{ticket.TicketNumber}: {ticket.Title}", "TicketClosed", variables);
                });
                return Ok(new { success = true, message = "Ticket closure confirmed." });
            }
            else
            {
                var emails = await _ticketService.GetAdminDevPmEmails(ticket.ProjectId);
                var variables = new Dictionary<string, string>()
                {
                    {"ProjectName", ticket.ProjectName},
                    {"TicketId", ticket.TicketNumber},
                    {"Title", ticket.Title},
                    {"ClosureNote", form.ClosureNote},
                    {"Requester", User.Identity?.Name ?? "Requester" },
                    {"AssignedTo", ticket.AssignedToName ?? string.Empty},
                    { "TicketUrl", ticket_url }
                };
                _ = Task.Run(async () =>
                {
                    await _emailService.SendEmailAsync(emails, $"[{ticket.Priority}] Ticket Closure Rejected - #{ticket.TicketNumber}: {ticket.Title}", "TicketClosureRejected", variables);
                });
                return Ok(new { success = true, message = "Requester rejected closure. Assigned developer notified." });
            }
        }
    }
}

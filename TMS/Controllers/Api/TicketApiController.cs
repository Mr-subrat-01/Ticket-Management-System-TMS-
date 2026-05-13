using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using TMS.BAL;
using TMS.Models;

namespace TMS.Controllers.Api
{
    [Authorize]
    [Route("tickets")]
    [ApiController]
    public class TicketApiController : BaseController
    {
        private readonly ITicketService _ticketService;
        private readonly EmailService _emailService;
        private readonly IProjectService _projectService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public TicketApiController(ITicketService ticketService, EmailService emailService, IProjectService projectService, IWebHostEnvironment webHostEnvironment)
        {
            _ticketService = ticketService;
            _emailService = emailService;
            _projectService = projectService;
            _webHostEnvironment = webHostEnvironment;
        }
        [HttpPost("comments")]
        public async Task<IActionResult> AddCommnet(TicketCommentForm form)
        {
           int res = await _ticketService.AddComment(form, CurrentUserId);
           if(res > 0)
            {
                return Ok(new { success = true, message = "Commnet Added succussfully" });
            }
            else
            {
                return BadRequest("Faild to add comment");
            }
        }
        [HttpGet("comments/{ticketNumber}")]
        public async Task<IActionResult> GetComments(string ticketNumber)
        {
            if (string.IsNullOrWhiteSpace(ticketNumber))
                return BadRequest("Ticket number is required.");
            var comments = await _ticketService.GetComments(ticketNumber);
            foreach (var comment in comments)
            {
                comment.IsYourComment = (comment.CommentedBy == CurrentUserId);
            }
            return Ok(comments);
        }
        [HttpGet("{ticket_number}")]
        public async Task<IActionResult> GetTicketDetails(string ticket_number)
        {
            bool isProjectManager = User.IsInRole(Roles.ProjectManager);
            bool isAdmin = User.IsInRole(Roles.Admin);
            var res = await _ticketService.GetTicketDetails(CurrentUserId, ticket_number, isProjectManager,isAdmin);
            var is_assign_to_you = false;
            var is_requester = false;
            if (res != null)
            {
                if (User.IsInRole(Roles.BusinessUser) && CurrentUserId != res.CreatedById){
                    return Unauthorized();
                }
                if (res.AssignedTo == CurrentUserId)
                {
                    var status = (res.Status ?? string.Empty).ToLowerInvariant();
                    if (status != "resolved" && status != "closed")
                    {
                        is_assign_to_you = true;
                    }
                }
                is_requester = (res.CreatedById == CurrentUserId);
            }

            var history = await _ticketService.GetTicketHistories(ticket_number);
            if (res != null && history != null) { 
               res.TicketHistories = history;
            }
            return Ok(new { data = res, isAssignToYou = is_assign_to_you, isRequester = is_requester });
        }

        [HttpPost("close")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.ProjectManager}")]
        public async Task<IActionResult> CloseTicketForceFully(TicketClosureConfirmForm form)
        {
            bool isPm = User.IsInRole(Roles.ProjectManager);
            bool isAdmin =User.IsInRole(Roles.Admin);
            var ticket = await _ticketService.GetTicketDetails(CurrentUserId, form.TicketNumber,isPm,isAdmin);
            if (ticket == null || ticket.Status == "Closed" || ticket.Status == "Resolved")
                return NotFound();

            int res = await _ticketService.CloseTicketForce(form, CurrentUserId);
            if (res <= 0)
                return BadRequest("Failed to close ticket");

            var ticket_url = $"{Request.Scheme}://{Request.Host}/ticket/index/{ticket.TicketNumber}";

            var emails = await _ticketService.GetAdminDevPmEmails(ticket.ProjectId);
            emails.Add(ticket.CreatedByEmail);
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
                await _emailService.SendEmailAsync(emails, $"[{ticket.Priority}] Ticket Closed - #{ticket.TicketNumber}: {ticket.Title}", "TicketClosed", variables);
            });
            return Ok(new { success = true, message = "Ticket closed." });
        }

        [HttpGet("projects")]
        public async Task<IActionResult> GetProjects()
        {
            var projects = await _projectService.GetProjectsForBusinessUser(CurrentUserId);
            return Ok(projects);
        }
        [HttpPost]
        [Authorize(Roles = $"{Roles.Developer},{Roles.BusinessUser}")]
        public async Task<IActionResult> CreateTicket([FromForm] TicketForm ticket)
        {
            if (User.IsInRole(Roles.Developer) && ticket.Requester_Id <=0) {
                return BadRequest("Requester id is required");
            }
            if (ticket.Files.Count > 0)
            {
                var allowedExtensions = new[] { ".png", ".jpg", ".jpeg" };
                var ticketAttachmentFolder = Path.Combine(_webHostEnvironment.WebRootPath, "ticket_attachments");
                if (!Directory.Exists(ticketAttachmentFolder))
                    Directory.CreateDirectory(ticketAttachmentFolder);
                foreach (var file in ticket.Files)
                {
                    if (file.Length > 5 * 1024 * 1024)
                    {
                        return BadRequest(new { success = false, message = $"File {file.FileName} exceeds 5MB." });
                    }
                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        return BadRequest(new { success = false, message = $"File {file.FileName} has invalid extension. Only .png, .jpg, .jpeg are allowed." });
                    }
                    var uniqueFileName = $"{Guid.NewGuid()}_{DateTime.Now:yyyyMMddHHmmssfff}{extension}";
                    var filePath = Path.Combine(ticketAttachmentFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    ticket.FilePaths.Add($"/ticket_attachments/{uniqueFileName}");
                }
                var res = await _ticketService.CreateNewTicket(ticket, !User.IsInRole(Roles.Developer) ? CurrentUserId : ticket.Requester_Id);
                if (res != null)
                {
                    var emails = await _ticketService.GetAdminDevPmEmails(ticket.ProjectId);
                    //emails.Remove(CurrentUserEmail);
                    var ticket_url = $"{Request.Scheme}://{Request.Host}/ticket/index/{res.TicketNumber}";

                    var varibales = new Dictionary<string, string>
                    {
                        {"ProjectName",res.ProjectName },
                        { "TicketId",res.TicketNumber },
                        { "Title", ticket.Title },
                        { "UserName", User.Identity?.Name ?? "User" },
                        { "Priority", ticket.Priority },
                        { "TicketUrl", ticket_url }
                    };
                    _ = Task.Run(async () =>
                    {
                        await _emailService.SendEmailAsync(emails, $"[{res.Priority}] New Ticket Created - #{res.TicketNumber}: {ticket.Title}", "TicketCreated", varibales);

                    });
                    return Ok(new { success = true, message = "Ticket issued successfully" });
                }
                else
                {
                    return BadRequest("Failed to create new ticket");
                }
            }
            else
            {
                return BadRequest("Invalid request");
            }
        }

       
    }
}

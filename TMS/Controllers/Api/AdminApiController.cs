using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using TMS.BAL;
using TMS.Models;

namespace TMS.Controllers.Api
{
    [Authorize(Roles = Roles.Admin)]
    [Route("root")]
    [ApiController]
    public class AdminApiController : BaseController
    {
        private readonly ITicketService _ticketService;
        private readonly IUserService _userService;
        private readonly IProjectService _projectService;
        public AdminApiController(ITicketService ticketService,IUserService userService, IProjectService projectService)
        {
            _userService = userService;
            _ticketService = ticketService;
            _projectService = projectService;
        }

        [HttpGet("tickets/{id?}")]
        public async Task<IActionResult> GetTickets(string? id=null)
        {
            if (!string.IsNullOrEmpty(id))
            {
                return Ok(id);
            }
            var res = await _ticketService.GetAllTicketsForAdmin();
            return Ok(res);
        }

        [HttpGet("users")]
        public async Task<IActionResult> UsersList(int page = 1, int pageSize = 10, string search_text = "")
        {
            var users = await _userService.GetUsers(page, pageSize, search_text);
            return Ok(users);
        }
        [HttpPost("users")]
        public async Task<IActionResult> StoreUser([FromBody] UserForm user)
        {
            if (user == null)
            {
                return BadRequest("Invalid data");
            }
            int check = await _userService.CheckUserExist(user.Email);
            if (check > 0)
            {
                return BadRequest("User already exist with this email");
            }
            int res = await _userService.InsertUser(user);
            if (res > 0)
            {
                return Ok(new { success = true, message = "User Added Successfully" });
            }
            else
            {
                return BadRequest("An error occured.");
            }
        }
        [HttpPut("users")]
        public async Task<IActionResult> UpdateUser([FromBody] UserForm user)
        {
            if (user == null || user.Id == 0)
            {
                return BadRequest("Invalid data");
            }
            var checkUser = await _userService.GetUserById(user.Id);
            if (checkUser == null)
            {
                return BadRequest("User not exist");
            }
            var checkEmail = await _userService.CheckUserExist(user.Email, user.Id);
            if (checkEmail > 0)
            {
                return BadRequest("User already exist with this email");
            }
            int res = await _userService.UpdateUser(user);
            if (res > 0)
            {
                return Ok(new { success = true, message = "User Updated Successfully" });
            }
            else
            {
                return BadRequest("An error occured.");
            }
        }
        [HttpGet("users/{id:int}")]
        public async Task<IActionResult> GetUser(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }
            var user = await _userService.GetUserById(id);
            if (user == null)
            {
                return BadRequest("No User Found");
            }
            return Ok(user);
        }

        [HttpDelete("users/{id:int}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }
            var user = await _userService.GetUserById(id);
            if (user == null)
            {
                return BadRequest("No User Found");
            }
            int res = await _userService.DeleteUser(id);
            if (res > 0)
            {
                return Ok(new { success = true, Message = "User deleted successfully" });
            }
            else
            {
                return BadRequest("An error occured.");
            }
        }

        [HttpGet("projects")]
        public async Task<IActionResult> ProjectList()
        {
            var projects = await _projectService.GetProjects();
            return Ok(projects);
        }
        [HttpGet("projects/{id:int}")]
        public async Task<IActionResult> GetProject(int id)
        {
            var project = await _projectService.GetProjectById(id);
            return Ok(project);
        }
        [HttpPost("projects")]
        public async Task<IActionResult> AddProject([FromBody] ProjectForm project)
        {
            if (project == null)
            {
                return BadRequest("Invalid data");
            }
            var check = await _projectService.GetProjectByName(project.ProjectName);
            if (check != null)
            {
                return BadRequest("This project name already exist");
            }
            int res = await _projectService.InsertProject(project);
            if (res > 0)
            {
                return Ok(new { success = true, Message = "Project added successfully" });
            }
            else
            {
                return BadRequest("Something went wrong,try again");
            }
        }
        [HttpPut("projects")]
        public async Task<IActionResult> UpdateProject([FromBody] ProjectForm project)
        {
            if (project == null)
            {
                return BadRequest("Invalid data");
            }
            var cehckExist = await _projectService.GetProjectById(project.Id);
            if (cehckExist == null)
            {
                return BadRequest("This project not exist");
            }
            var check = await _projectService.GetProjectByName(project.ProjectName, project.Id);
            if (check != null)
            {
                return BadRequest("This project name already exist");
            }
            int res = await _projectService.UpdateProject(project);
            if (res > 0)
            {
                return Ok(new { success = true, Message = "Project updated successfully" });
            }
            else
            {
                return BadRequest("Something went wrong,try again");
            }
        }
        [HttpDelete("projects/{id:int}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid ID");
            }
            var project = await _projectService.GetProjectById(id);
            if (project == null)
            {
                return BadRequest("No Project Found");
            }
            int res = await _projectService.DeleteProject(id);
            if (res > 0)
            {
                return Ok(new { success = true, Message = "Project deleted successfully" });
            }
            else
            {
                return BadRequest("An error occured.");
            }
        }
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var res = await _userService.GetAdminDashboardStats();
            return Ok(res);
        }
        [HttpGet("projectwise-report")]
        public async Task<IActionResult> GetDateWiseReport([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            var now = DateTime.UtcNow;
            var start = fromDate ?? new DateTime(now.Year, now.Month, 1);
            var end = toDate ?? now;

            var res = await _ticketService.GetProjectWiseReportsForAdmin(start, end);
            return Ok(res);
        }

        [HttpGet("ticketwise-report")]
        public async Task<IActionResult> GetTicketWiseReport([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            var now = DateTime.UtcNow;
            var start = fromDate ?? new DateTime(now.Year, now.Month, 1);
            var end = toDate ?? now;

            var res = await _ticketService.GetTicketWiseReportsForAdmin(start, end);
            return Ok(res);
        }

        [HttpGet("export-report")]
        public async Task<IActionResult> ExportReport([FromQuery] string reportType,[FromQuery] string format,[FromQuery] DateTime? fromDate,[FromQuery] DateTime? toDate)
        {
            var now = DateTime.UtcNow;
            var start = fromDate ?? new DateTime(now.Year, now.Month, 1);
            var end = toDate ?? now;

            string headerText = $"Report From {start:yyyy-MM-dd} To {end:yyyy-MM-dd}";

            if (reportType?.ToLower() == "project")
            {
                var data = await _ticketService.GetProjectWiseReportsForAdmin(start, end);

                return format?.ToLower() switch
                {
                    "csv" => ExportProjectCsv(data),
                    "excel" => ExportProjectExcel(data),
                    "pdf" => ExportProjectPdf(data, headerText),
                    _ => BadRequest("Invalid format. Use csv|excel|pdf")
                };
            }
            else if (reportType?.ToLower() == "ticket")
            {
                var data = await _ticketService.GetTicketWiseReportsForAdmin(start, end);

                return format?.ToLower() switch
                {
                    "csv" => ExportTicketCsv(data),
                    "excel" => ExportTicketExcel(data),
                    "pdf" => ExportTicketPdf(data, headerText),
                    _ => BadRequest("Invalid format. Use csv|excel|pdf")
                };
            }

            return BadRequest("Invalid reportType. Use project|ticket");
        }

        private IActionResult ExportTicketPdf(IEnumerable<TicketWiseReport> data, string headerText)
        {
            throw new NotImplementedException();
        }

        private IActionResult ExportTicketExcel(IEnumerable<TicketWiseReport> data)
        {
            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var worksheet = workbook.AddWorksheet("Ticket Report");

            worksheet.Cell(1, 1).Value = "Ticket Id";
            worksheet.Cell(1, 2).Value = "Ticket Title";
            worksheet.Cell(1, 3).Value = "Project Name";
            worksheet.Cell(1, 4).Value = "Status";
            worksheet.Cell(1, 5).Value = "Created At";

            int row = 2;
            foreach (var item in data)
            {
                worksheet.Cell(row,1).Value=item.TicketNumber;
                worksheet.Cell(row,2).Value= item.Title;
                worksheet.Cell(row,3).Value= item.ProjectName;
                worksheet.Cell(row,4).Value= item.Status;
                worksheet.Cell(row,5).Value= item.CreatedAt.ToString("dd/MM/yyyy");
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();
            return File(content, "application/vnd.openxmlformats-officedocument-spreadsheetml.sheet","TicketReport.xlsx");
        }

        private IActionResult ExportTicketCsv(IEnumerable<TicketWiseReport> data)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Project,TicketNumber,Title,Status,CreatedAt");

            foreach (var item in data)
            {
                sb.AppendLine($"{item.ProjectName},{item.TicketNumber},{item.Title},{item.Status},{item.CreatedAt:dd-MM-yyyy}");
            }
            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "TicketReport.csv");
        }

        private IActionResult ExportProjectPdf(IEnumerable<DateWiseReport> data, string headerText)
        {
            throw new NotImplementedException();
        }

        private IActionResult ExportProjectExcel(IEnumerable<DateWiseReport> data)
        {
            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var worksheet = workbook.AddWorksheet("Project Report");

            worksheet.Cell(1, 1).Value = "Project Name";
            worksheet.Cell(1, 2).Value = "Total Tickets";
            worksheet.Cell(1, 3).Value = "Open Tickets";
            worksheet.Cell(1, 4).Value = "InProgress Tickets";
            worksheet.Cell(1, 5).Value = "Resolved Tickets";
            int row = 2;
            foreach (var item in data)
            {
                worksheet.Cell(row, 1).Value = item.ProjectName;
                worksheet.Cell(row, 2).Value = item.TotalTickets;
                worksheet.Cell(row, 3).Value = item.OpenTtickets;
                worksheet.Cell(row, 4).Value = item.InProgressTickets;
                worksheet.Cell(row, 5).Value = item.ResolvedTickets;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ProjectReport.xlsx");
        }

        private IActionResult ExportProjectCsv(IEnumerable<DateWiseReport> data)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Project Name,Total Tickets,Open Tickets,InProgress Tickets,Resolved Tickets");
            foreach (var item in data)
            {
                sb.AppendLine($"{item.ProjectName}, {item.TotalTickets}, {item.OpenTtickets}, {item.InProgressTickets}, {item.ResolvedTickets}");
            }
            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "ProjectReport.csv");
        }
    }
}

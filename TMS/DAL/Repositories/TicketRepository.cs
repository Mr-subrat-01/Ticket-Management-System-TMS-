using Dapper;
using System.Data;
using System.Net.NetworkInformation;
using TMS.Models;

namespace TMS.DAL.Repositories
{
    public class TicketRepository:ITicketRepository
    {
        private readonly AppDbContext _context;
        private readonly string sp_bizuser;
        private readonly string sp_devuser;
        private readonly string sp_project;
        private readonly string sp_email;
        private readonly string sp_report;
        public TicketRepository(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            sp_bizuser = configuration["AppSettings:BIZ_USER_SP"]!;
            sp_devuser = configuration["AppSettings:DEV_USER_SP"]!;
            sp_project = configuration["AppSettings:PROJECT_SP"]!;
            sp_email = configuration["AppSettings:MAIL_SP"]!;
            sp_report = configuration["AppSettings:REPORT_SP"]!;
        }
        public async Task<TicketDetailsAfterInsert> CreateNewTicketAsync(TicketForm ticket, int user_id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "INSERT");
                parameters.Add("@title", ticket.Title);
                parameters.Add("@user_id", user_id);
                parameters.Add("@project_id", ticket.ProjectId);
                parameters.Add("@category_id", ticket.CategoryId);
                parameters.Add("@subcategory_id", ticket.CategoryId);
                parameters.Add("@issue_type_id", ticket.IssueTypeId);
                parameters.Add("@priority", ticket.Priority);
                parameters.Add("@description", ticket.Description);
                parameters.Add("@file_paths", string.Join(',', ticket.FilePaths));
                var res = await conn.QuerySingleAsync<TicketDetailsAfterInsert>(sp_bizuser, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<IEnumerable<TicketListViewForBusinessUser>> GetTicketListAsync(int user_id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "SELECT_T");
                parameters.Add("@user_id", user_id);
                var res = await conn.QueryAsync<TicketListViewForBusinessUser>(sp_bizuser, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<IEnumerable<TicketListViewForDevloperOrProjectManagerOrAdmin>> GetTicketListForDevOrPmAsync(int user_id, bool isDeveloper)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "SELECT_T");
                parameters.Add("@user_id", user_id);
                var res = await conn.QueryAsync<TicketListViewForDevloperOrProjectManagerOrAdmin>(isDeveloper ? sp_devuser : sp_project, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<TicketDetailsView?> GetTicketDetailsAsync(int user_id, string ticket_number,bool isProjectManager,bool isAdmin =false)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
               
                parameters.Add("@action", isAdmin ? "TKT_DETAILS_A" :"TKT_DETAILS");
                if (!isAdmin) parameters.Add("@user_id", user_id);
                parameters.Add("@ticket_number", ticket_number);
                var res = await conn.QueryFirstOrDefaultAsync<TicketDetailsView>((isProjectManager || isAdmin) ? sp_project : sp_devuser, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<int> AssignTicketToDevAsync(string ticket_number,int dev_id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", dev_id);
                parameters.Add("@ticket_number", ticket_number);
                parameters.Add("@action", "TAKE");
                var res = await conn.ExecuteAsync(sp_devuser, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<TicketReAssignResponse?> ReAssignTicketToDevAsync(TicketReassignForm form,int user_id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@user_id", user_id);
                parameters.Add("@reassigned_to", form.DeveloperId);
                parameters.Add("@ticket_number", form.TicketNumber);
                parameters.Add("@root_cause", form.RootCauseAnalysis);
                parameters.Add("@resolution_time", form.TimeTaken);
                parameters.Add("@action", "ASSIGN_OTHER");
                var res = await conn.QuerySingleOrDefaultAsync<TicketReAssignResponse>(sp_devuser, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<int> MarkAsCompleteTicketAsync(TicketCompleteForm form)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "RESOLVED");
                parameters.Add("@ticket_number", form.TicketNumber);
                parameters.Add("@resolution_time", form.TimeTaken);
                var res = await conn.ExecuteAsync(sp_devuser, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<int> RequestClosureTicketAsync(TicketClosureRequestForm form, int devId)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "REQUEST_CLOSURE");
                parameters.Add("@ticket_number", form.TicketNumber);
                parameters.Add("@resolution_time", form.TimeTaken);
                parameters.Add("@root_cause", form.RootCauseAnalysis);
                parameters.Add("@user_id", devId);
                var res = await conn.ExecuteAsync(sp_devuser, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<int> SetClosureConfirmationAsync(TicketClosureConfirmForm form, int userId)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            if (form.IsConfirmed)
            {
                parameters.Add("@action", "CLOSURE_CONFIRM");
            }
            else
            {
                parameters.Add("@action", "CLOSURE_REJECT");
            }
            parameters.Add("@ticket_number", form.TicketNumber);
            parameters.Add("@closure_note", form.ClosureNote);
            parameters.Add("@user_id", userId);
            var res = await conn.ExecuteAsync(sp_bizuser, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<int> CloseTicketForceAsync(TicketClosureConfirmForm form, int userId)
        {
            using var conn = _context.Connect();
            var parameters = new DynamicParameters();
            parameters.Add("@action", "FORCE_CLOSE");
            parameters.Add("@ticket_number", form.TicketNumber);
            parameters.Add("@closure_note", form.ClosureNote);
            parameters.Add("@user_id", userId);
            var res = await conn.ExecuteAsync(sp_bizuser, parameters, commandType: CommandType.StoredProcedure);
            return res;
        }
        public async Task<int> AddCommentAsync(TicketCommentForm form, int user_id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "TKT_COMMENT");
                parameters.Add("@ticket_number", form.TicketNumber);
                parameters.Add("@comment", form.Comment);
                parameters.Add("@user_id", user_id);
                var res = await conn.ExecuteAsync(sp_bizuser, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<IEnumerable<TicketCommentView>> GetCommentsAsync(string ticket_number)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "FETCH_COMMENTS");
                parameters.Add("@ticket_number", ticket_number);
                var res = await conn.QueryAsync<TicketCommentView>(sp_bizuser, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<IEnumerable<TicketListViewForDevloperOrProjectManagerOrAdmin>> GetAllTicketsForAdminAsync()
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "SELECT_ALL_T");
                var res = await conn.QueryAsync<TicketListViewForDevloperOrProjectManagerOrAdmin>(sp_project, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }

        public async Task<List<string>> GetAdminDevPmEmailsAsync(int project_id)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "GET_EMAILS");
                parameters.Add("@project_id", project_id);
                var res = await conn.QueryAsync<string>(sp_email, parameters, commandType: CommandType.StoredProcedure);
                return res.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<IEnumerable<DateWiseReport>> GetProjectWiseReportsForAdminAsync(DateTime fromdate, DateTime todate,int project_id = 0)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "PROJECT_WISE");
                parameters.Add("@project_id", project_id);
                parameters.Add("@from_date", fromdate);
                parameters.Add("@to_date", todate);
                var res = await conn.QueryAsync<DateWiseReport>(sp_report, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<IEnumerable<TicketWiseReport>> GetTicketWiseReportsForAdminAsync(DateTime fromdate, DateTime todate, int project_id = 0)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "TICKET_WISE");
                parameters.Add("@project_id", project_id);
                parameters.Add("@from_date", fromdate);
                parameters.Add("@to_date", todate);
                var res = await conn.QueryAsync<TicketWiseReport>(sp_report, parameters, commandType: CommandType.StoredProcedure);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
        public async Task<List<TicketHistory>> GetTicketHistoriesAsync(string ticket_number)
        {
            try
            {
                using var conn = _context.Connect();
                var parameters = new DynamicParameters();
                parameters.Add("@action", "TKT_HISTORY");
                parameters.Add("@ticket_number", ticket_number);
                var res = (await conn.QueryAsync<TicketHistory>(sp_project, parameters, commandType: CommandType.StoredProcedure)).ToList();
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occured", ex);
            }
        }
    }
}

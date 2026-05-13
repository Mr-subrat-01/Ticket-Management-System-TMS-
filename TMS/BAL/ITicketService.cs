using TMS.Models;

namespace TMS.BAL
{
    public interface ITicketService
    {
        // Business user
        Task<TicketDetailsAfterInsert> CreateNewTicket(TicketForm ticket, int user_id);
        Task<IEnumerable<TicketListViewForBusinessUser>> GetTicketList(int user_id);
        Task<IEnumerable<TicketListViewForDevloperOrProjectManagerOrAdmin>> GetTicketListForDevOrPm(int user_id,bool isDeveloper);
        Task<TicketDetailsView?> GetTicketDetails(int user_id, string ticket_number, bool isProjectManager=false, bool isAdmin = false);
        Task<int> AssignTicketToDev(string ticket_number, int dev_id);
        Task<TicketReAssignResponse?> ReAssignTicketToDev(TicketReassignForm form, int user_id);
        Task<int> MarkAsCompleteTicket(TicketCompleteForm form);
        Task<int> RequestClosureTicket(TicketClosureRequestForm form, int devId);
      
        Task<int> SetClosureConfirmation(TicketClosureConfirmForm form, int userId);
        Task<int> CloseTicketForce(TicketClosureConfirmForm form, int userId);
        Task<int> AddComment(TicketCommentForm form, int user_id);
        Task<IEnumerable<TicketCommentView>> GetComments(string ticket_number);
        Task<IEnumerable<TicketListViewForDevloperOrProjectManagerOrAdmin>> GetAllTicketsForAdmin();
        Task<List<string>> GetAdminDevPmEmails(int project_id);
        Task<IEnumerable<DateWiseReport>> GetProjectWiseReportsForAdmin(DateTime fromdate, DateTime todate, int project_id = 0);
        Task<IEnumerable<TicketWiseReport>> GetTicketWiseReportsForAdmin(DateTime fromdate, DateTime todate, int project_id = 0);

        Task<List<TicketHistory>> GetTicketHistories(string ticket_number);
    }
}

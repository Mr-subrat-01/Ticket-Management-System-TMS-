using TMS.Models;

namespace TMS.DAL.Repositories
{
    public interface ITicketRepository
    {
        Task<TicketDetailsAfterInsert> CreateNewTicketAsync(TicketForm ticket, int user_id);
        Task<IEnumerable<TicketListViewForBusinessUser>> GetTicketListAsync(int user_id);
        Task<IEnumerable<TicketListViewForDevloperOrProjectManagerOrAdmin>> GetTicketListForDevOrPmAsync(int user_id,bool isDeveloper);
        Task<TicketDetailsView?> GetTicketDetailsAsync(int user_id, string ticket_number,bool isProjectManager=false, bool isAdmin = false);
        Task<int> AssignTicketToDevAsync(string ticket_number,int dev_id);
        Task<TicketReAssignResponse?> ReAssignTicketToDevAsync(TicketReassignForm form, int user_id);
        Task<int> MarkAsCompleteTicketAsync(TicketCompleteForm form);
        Task<int> RequestClosureTicketAsync(TicketClosureRequestForm form, int devId);
       
        Task<int> SetClosureConfirmationAsync(TicketClosureConfirmForm form, int userId);
        Task<int> CloseTicketForceAsync(TicketClosureConfirmForm form,int userId);
        Task<int> AddCommentAsync(TicketCommentForm form,int user_id);
        Task<IEnumerable<TicketCommentView>> GetCommentsAsync(string ticket_number);
        Task<IEnumerable<TicketListViewForDevloperOrProjectManagerOrAdmin>> GetAllTicketsForAdminAsync();
        Task<List<string>> GetAdminDevPmEmailsAsync(int project_id);
        Task<IEnumerable<DateWiseReport>> GetProjectWiseReportsForAdminAsync(DateTime fromdate, DateTime todate, int project_id = 0);
        Task<IEnumerable<TicketWiseReport>> GetTicketWiseReportsForAdminAsync(DateTime fromdate, DateTime todate, int project_id=0);

        Task<List<TicketHistory>> GetTicketHistoriesAsync(string ticket_number);
    }
}

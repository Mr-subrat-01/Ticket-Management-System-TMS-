using TMS.DAL.Repositories;
using TMS.Models;

namespace TMS.BAL
{
    public class TicketService:ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        public TicketService(ITicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }
        public Task<TicketDetailsAfterInsert> CreateNewTicket(TicketForm ticket, int user_id)
        {
            return _ticketRepository.CreateNewTicketAsync(ticket, user_id);
        }
        public Task<IEnumerable<TicketListViewForBusinessUser>> GetTicketList(int user_id)
        {
            return _ticketRepository.GetTicketListAsync(user_id);
        }
        public Task<IEnumerable<TicketListViewForDevloperOrProjectManagerOrAdmin>> GetTicketListForDevOrPm(int user_id,bool isDeveloper)
        {
            return _ticketRepository.GetTicketListForDevOrPmAsync(user_id,isDeveloper);
        }
        public Task<TicketDetailsView?> GetTicketDetails(int user_id, string ticket_number, bool isProjectManager, bool isAdmin = false)
        {
            return _ticketRepository.GetTicketDetailsAsync(user_id,ticket_number,isProjectManager,isAdmin);
        }
        public Task<int> AssignTicketToDev(string ticket_number, int dev_id)
        {
            return _ticketRepository.AssignTicketToDevAsync(ticket_number,dev_id);
        }
        public Task<TicketReAssignResponse?> ReAssignTicketToDev(TicketReassignForm form, int user_id)
        {
            return _ticketRepository.ReAssignTicketToDevAsync(form,user_id);
        }
        public Task<int> MarkAsCompleteTicket(TicketCompleteForm form)
        {
            return _ticketRepository.MarkAsCompleteTicketAsync(form);
        }
        public Task<int> RequestClosureTicket(TicketClosureRequestForm form, int devId)
        {
            return _ticketRepository.RequestClosureTicketAsync(form, devId);
        }
        public Task<int> SetClosureConfirmation(TicketClosureConfirmForm form, int userId)
        {
            return _ticketRepository.SetClosureConfirmationAsync(form, userId);
        }
        public Task<int> CloseTicketForce(TicketClosureConfirmForm form, int userId)
        {
            return _ticketRepository.CloseTicketForceAsync(form, userId);
        }
        public Task<int> AddComment(TicketCommentForm form, int user_id)
        {
            return _ticketRepository.AddCommentAsync(form,user_id);
        }
        public Task<IEnumerable<TicketCommentView>> GetComments(string ticket_number)
        {
            return _ticketRepository.GetCommentsAsync(ticket_number);
        }
        public Task<IEnumerable<TicketListViewForDevloperOrProjectManagerOrAdmin>> GetAllTicketsForAdmin()
        {
            return _ticketRepository.GetAllTicketsForAdminAsync();
        }
        public Task<List<string>> GetAdminDevPmEmails(int project_id)
        {
            return _ticketRepository.GetAdminDevPmEmailsAsync(project_id);
        }
       public Task<IEnumerable<DateWiseReport>> GetProjectWiseReportsForAdmin(DateTime fromdate, DateTime todate, int project_id = 0)
        {
            return _ticketRepository.GetProjectWiseReportsForAdminAsync(fromdate, todate, project_id);
        }
        public Task<IEnumerable<TicketWiseReport>> GetTicketWiseReportsForAdmin(DateTime fromdate, DateTime todate, int project_id = 0)
        {
            return _ticketRepository.GetTicketWiseReportsForAdminAsync(fromdate, todate, project_id);
        }
        public Task<List<TicketHistory>> GetTicketHistories(string ticket_number)
        {
            return _ticketRepository.GetTicketHistoriesAsync(ticket_number);
        }
    }
}

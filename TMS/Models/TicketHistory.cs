namespace TMS.Models
{
    public class TicketHistory
    {
        public int Id { get; set; }
        public string OldStatus { get; set; } = string.Empty;
        public string NewStatus { get; set; } = string.Empty;
        public string ResolutionTime { get; set; } = string.Empty;
        public string RootCauseAnalysis { get; set; } = string.Empty;
        public string ActionType { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public string ChnagedBy { get; set; } = string.Empty;
        public string AssignedTo { get; set; } = string.Empty;
    }
}

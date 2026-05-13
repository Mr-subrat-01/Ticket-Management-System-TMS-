namespace TMS.Models
{
    public class TicketAttachment
    {
        public int Id { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public int TicketId { get; set; }
        public int UploadedBy { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}

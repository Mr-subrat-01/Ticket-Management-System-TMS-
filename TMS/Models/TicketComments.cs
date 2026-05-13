using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TMS.Models
{
    public class TicketCommentForm
    {
        [Required]
        public string TicketNumber { get; set; } =string.Empty;
        [Required]
        [MaxLength(500)]
        public string Comment { get; set; } = string.Empty;
    }
    public class TicketCommentView
    {
        public string Comment { get; set; } = string.Empty;
        public string CommentedByName { get; set; } = string.Empty;
        public bool IsYourComment {  get; set; } 
        [JsonIgnore]
        public int CommentedBy { get; set; }
    }
}

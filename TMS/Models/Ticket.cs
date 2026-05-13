using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TMS.Models
{
    public class TicketForm
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Title { get; set; } = string.Empty;
        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string Priority { get; set; } = string.Empty;
        [Required]
        public int ProjectId { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public int SubCategoryId { get; set; }
        [Required]
        public int IssueTypeId { get; set; }
        [Required]
        [MaxLength(3)]
        [MinLength(1)]
        public List<IFormFile> Files { get; set; } = new List<IFormFile>();
        public int Requester_Id { get; set; }
        public List<string> FilePaths { get; set; } = new List<string>();
    }
    public class TicketListViewForBusinessUser
    {
        public string TicketNumber { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
    public class TicketViewModelForBusinessUser 
    {
        public IEnumerable<TicketListViewForBusinessUser> Tickets { get; set; } = new List<TicketListViewForBusinessUser>();
        public Pegination Pegination { get; set; } = new Pegination();
    }
    public class TicketListViewForDevloperOrProjectManagerOrAdmin
    {
        public string TicketNumber { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
    public class TicketViewModelForDevloperOrProjectManagerOrAdmin
    {
        public IEnumerable<TicketListViewForDevloperOrProjectManagerOrAdmin> Tickets { get; set; } = new List<TicketListViewForDevloperOrProjectManagerOrAdmin>();
        public Pegination Pegination { get; set; } = new Pegination();
    }

    public class TicketDetailsView
    {
        public string TicketNumber { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string SubCategoryName { get; set; } = string.Empty;
        public string IssueTypeName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
    public int CreatedById { get; set; }
        public string? AssignedToName { get; set; } = string.Empty;
        public string Attachments { get; set; } = string.Empty;
        public string? ResolutionTime { get; set; } = string.Empty;
        public string RootCauseAnalysis { get; set; } = string.Empty;
        public string ClosureNotes { get; set; } = string.Empty;
        public bool WorkaroundProvided { get; set; }
        public bool ClosureConfirmed { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? AssignedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        [JsonIgnore]
        public int AssignedTo { get; set; }
        public int ProjectId { get; set; }
        [JsonIgnore]
        public string CreatedByEmail { get; set; } = string.Empty;
        public List<TicketHistory> TicketHistories { get; set; } = new List<TicketHistory>();
    }

    public class TicketCompleteForm
    {
        [Required]
        public string TicketNumber { get; set; } = string.Empty;
        [Required]
        public string TimeTaken { get; set; } = string.Empty;
    }

    public class TicketClosureRequestForm
    {
        [Required]
        public string TicketNumber { get; set; } = string.Empty;
        [Required]
        public string TimeTaken { get; set; } = string.Empty;
        [Required]
        public string RootCauseAnalysis { get; set; } = string.Empty;
    }
    public class TicketReassignForm
    {
        [Required]
        [MaxLength(50)]
        public string TicketNumber { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string TimeTaken { get; set; } = string.Empty;
        [Required]
        [MaxLength(3000)]
        public string RootCauseAnalysis { get; set; } = string.Empty;
        [Required]
        public int DeveloperId { get; set; }
    }
    public class TicketAssignForm
    {
        [Required]
        [MaxLength(50)]
        public string TicketNumber { get; set; } = string.Empty;
        public string? TimeTaken { get; set; } = null;
        [Required]
        [MaxLength(3000)]
        public string RootCauseAnalysis { get; set; } = string.Empty;
        [Required]
        public int DeveloperId { get; set; }
    }
    public class TicketReAssignResponse
    {
        public string ProjectName { get; set; } = string.Empty;
        public string TicketId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string AssignerName { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string DevEmail { get; set; } = string.Empty; 
    }
    public class TicketClosureConfirmForm
    {
        [Required]
        public string TicketNumber { get; set; } = string.Empty;
        [Required]
        [MaxLength(2000)]
        public string ClosureNote { get; set; } = string.Empty;
        public bool IsConfirmed { get; set; } = true;
    }

    public class TicketDetailsAfterInsert
    {
        public string TicketNumber { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string SubCategoryName { get; set; } = string.Empty;
        public string IssueTypeName { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
    }
    public class DateWiseReport
    {
        public string ProjectName { get; set; } = string.Empty;
        public int TotalTickets { get; set; }
        public int OpenTtickets { get; set; }
        public int InProgressTickets { get; set; }
        public int ResolvedTickets { get; set; }
    }
    public class TicketWiseReport
    {
        public string ProjectName { get; set; } = string.Empty;
        public string TicketNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

  
}

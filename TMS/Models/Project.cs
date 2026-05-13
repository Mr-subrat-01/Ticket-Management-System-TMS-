using System.ComponentModel.DataAnnotations;

namespace TMS.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string? Description { get; set; } = null;
        public DateTime CreatedAt { get; set; }
    }

    public class ProjectForm
    {
        public int Id { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string? Description { get; set; } = null;
        public int PmId { get; set; }
    }
    public class ProjectViewModel
    {
        public int Id { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string? Description { get; set; } = null;
        public int PmId { get; set; }
        public string ProjectManagerName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class ProjectViewStats
    {
        public int Id { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string? Description { get; set; } = null;
        public int InProgress { get; set; }
        public int OpenStatus { get; set; }
        public int Resolved { get; set; }
    }

    public class ProjectAssignForm
    {
        [Required]
        public int ProjectId { get; set; }
        [Required]
        public List<int> UserIds { get; set; } = new List<int>();
    }

}

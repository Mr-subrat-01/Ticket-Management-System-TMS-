using System.ComponentModel.DataAnnotations;

namespace TMS.Models
{
   

  

    public class TicketSource
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ProjectId { get; set; }
    }

    public class ImpactLevel
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ProjectId { get; set; }
    }

    public class Module
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ProjectId { get; set; }
    }

    public class ProjectConfigurationForm
    {
        public int ProjectId { get; set; }
        public List<string> Categories { get; set; } = new List<string>();
        public Dictionary<string, List<string>> SubCategories { get; set; } = new Dictionary<string, List<string>>();
        public List<string> TicketSources { get; set; } = new List<string>();
        public List<string> ImpactLevels { get; set; } = new List<string>();
        public List<string> Modules { get; set; } = new List<string>();
    }
}
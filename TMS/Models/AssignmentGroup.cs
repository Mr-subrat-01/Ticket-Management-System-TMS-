using System.ComponentModel.DataAnnotations;

namespace TMS.Models
{
    public class AssignmentGroup
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
    public class AssignmentGroupForm
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }

}

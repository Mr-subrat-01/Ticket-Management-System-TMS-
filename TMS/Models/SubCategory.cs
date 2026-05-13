using System.ComponentModel.DataAnnotations;

namespace TMS.Models
{
    public class SubCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;   
    }
    public class SubCategoryForm
    {
        [Key]
        public int Id { get; set; }
        [Required,MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required(ErrorMessage ="Category is required ")]
        public int CategoryId { get; set; }
        public bool IsActive { get; set; } = true;   
    }
}

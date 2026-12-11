using System.ComponentModel.DataAnnotations;

namespace CCMS.BLL.DTOs
{
    public class CategoryCreateDTO
    {
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}
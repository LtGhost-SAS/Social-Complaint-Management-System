using System.ComponentModel.DataAnnotations;

namespace CCMS.BLL.DTOs
{
    public class ComplaintCreateDTO
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Location { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(30)]
        public string Priority { get; set; } = "Medium";
    }
}
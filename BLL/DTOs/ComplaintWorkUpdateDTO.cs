using System.ComponentModel.DataAnnotations;

namespace CCMS.BLL.DTOs
{
    public class ComplaintWorkUpdateDTO
    {
        [Required]
        [StringLength(30)]
        public string Status { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string ProgressDescription { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Remarks { get; set; }
    }
}
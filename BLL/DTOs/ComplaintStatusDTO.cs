using System.ComponentModel.DataAnnotations;

namespace CCMS.BLL.DTOs
{
    public class ComplaintStatusDTO
    {
        [Required]
        [StringLength(30)]
        public string Status { get; set; } = string.Empty;
    }
}
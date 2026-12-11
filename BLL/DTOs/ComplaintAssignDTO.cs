using System.ComponentModel.DataAnnotations;

namespace CCMS.BLL.DTOs
{
    public class ComplaintAssignDTO
    {
        [Required]
        public int AssignedStaffId { get; set; }

        public DateTime? Deadline { get; set; }
    }
}
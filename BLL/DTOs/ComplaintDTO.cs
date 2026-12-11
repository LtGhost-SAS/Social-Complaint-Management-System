namespace CCMS.BLL.DTOs
{
    public class ComplaintDTO
    {
        public int ComplaintId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        public DateTime? Deadline { get; set; }

        public int UserId { get; set; }

        public string? UserName { get; set; }

        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public int DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public int? AssignedStaffId { get; set; }

        public string? AssignedStaffName { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace CCMS.DAL.Models;

public class Complaint
{
    public int ComplaintId { get; set; }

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
    [StringLength(30)]
    public string Status { get; set; } = "Pending";

    [Required]
    [StringLength(30)]
    public string Priority { get; set; } = "Medium";

    public DateTime? Deadline { get; set; }

    // Foreign Keys
    public int UserId { get; set; }

    public int CategoryId { get; set; }

    public int DepartmentId { get; set; }

    public int? AssignedStaffId { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;

    public Category Category { get; set; } = null!;

    public Department Department { get; set; } = null!;

    public User? AssignedStaff { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace CCMS.DAL.Models;

public class User
{
    public int UserId { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Role { get; set; } = string.Empty;

    public int? DepartmentId { get; set; }

    // Navigation Properties
    public Department? Department { get; set; }

    public ICollection<Complaint> SubmittedComplaints { get; set; }
        = new List<Complaint>();

    public ICollection<Complaint> AssignedComplaints { get; set; }
        = new List<Complaint>();
}
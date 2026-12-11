using System.ComponentModel.DataAnnotations;

namespace CCMS.DAL.Models;

public class Department
{
    public int DepartmentId { get; set; }

    [Required]
    [StringLength(100)]
    public string DepartmentName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    // Navigation Properties
    public ICollection<User> Users { get; set; }
        = new List<User>();

    public ICollection<Complaint> Complaints { get; set; }
        = new List<Complaint>();
}
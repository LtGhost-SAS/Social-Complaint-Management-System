using System.ComponentModel.DataAnnotations;

namespace CCMS.DAL.Models;

public class Category
{
    public int CategoryId { get; set; }

    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    // Navigation Property
    public ICollection<Complaint> Complaints { get; set; }
        = new List<Complaint>();
}
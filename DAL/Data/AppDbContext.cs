using CCMS.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CCMS.DAL.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Department> Departments { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Complaint> Complaints { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User - Department (Many Users belong to One Department)
        modelBuilder.Entity<User>()
            .HasOne(u => u.Department)
            .WithMany(d => d.Users)
            .HasForeignKey(u => u.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Complaint - Resident (One User submits Many Complaints)
        modelBuilder.Entity<Complaint>()
            .HasOne(c => c.User)
            .WithMany(u => u.SubmittedComplaints)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Complaint - Assigned Staff
        modelBuilder.Entity<Complaint>()
            .HasOne(c => c.AssignedStaff)
            .WithMany(u => u.AssignedComplaints)
            .HasForeignKey(c => c.AssignedStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        // Complaint - Category
        modelBuilder.Entity<Complaint>()
            .HasOne(c => c.Category)
            .WithMany(cat => cat.Complaints)
            .HasForeignKey(c => c.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Complaint - Department
        modelBuilder.Entity<Complaint>()
            .HasOne(c => c.Department)
            .WithMany(d => d.Complaints)
            .HasForeignKey(c => c.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique Email
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
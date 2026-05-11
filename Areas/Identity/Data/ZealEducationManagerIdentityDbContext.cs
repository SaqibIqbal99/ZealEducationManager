using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Models;
using ZealEducationManager.Data;

namespace ZealEducationManager.Areas.Identity.Data;

public class ZealEducationManagerIdentityDbContext : IdentityDbContext<ApplicationUser>
{
    public ZealEducationManagerIdentityDbContext(DbContextOptions<ZealEducationManagerIdentityDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses { get; set; }
    public DbSet<Batch> Batches { get; set; }
    public DbSet<Candidate> Candidates { get; set; }
    public DbSet<Faculty> Faculties { get; set; }
    public DbSet<Enquiry> Enquiries { get; set; }
    public DbSet<Exam> Exams { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Fine> Fines { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<ExamResult> ExamResults { get; set; }
    public DbSet<Installment> Installments { get; set; }
    public DbSet<Certificate> Certificates { get; set; }
    public DbSet<Material> Materials { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<ContactForm> ContactForms { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Cascade cycle se bachne ke liye
        builder.Entity<Candidate>()
            .HasOne(c => c.Course)
            .WithMany()
            .HasForeignKey(c => c.CourseId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<Candidate>()
            .HasOne(c => c.Batch)
            .WithMany()
            .HasForeignKey(c => c.BatchId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
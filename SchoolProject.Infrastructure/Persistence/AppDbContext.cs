using System;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using SchoolProject.Domain.Entities;

namespace SchoolProject.Infrastructure.Persistence;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<Department> Departments { get; set; }
    public DbSet<DepartmentSubject> DepartmentSubjects { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<InstructorSubject> InstructorSubjects { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<StudentSubject> StudentSubjects { get; set; }

    public DbSet<Subject> Subjects { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        modelBuilder.Entity<DepartmentSubject>()
       .HasKey(ds => new { ds.DID, ds.SubID });

        modelBuilder.Entity<InstructorSubject>()
       .HasKey(ds => new { ds.InsId, ds.SubId });

        modelBuilder.Entity<StudentSubject>()
     .HasKey(ds => new { ds.StudID, ds.SubID });

        #region Relations
        // Department ↔ Manager (One-to-One)

        modelBuilder.Entity<Department>()
           .HasOne(d => d.Manager)
           .WithMany()
           .HasForeignKey(d => d.InstructorManager)
           .OnDelete(DeleteBehavior.Restrict);
        #endregion

    }

}

using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolProject.Domain.Entities;

namespace SchoolProject.Infrastructure.Configuration;

public class InstructorConfigurations : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> modelBuilder)
    {
         modelBuilder
        .HasOne(i => i.Department)
        .WithMany(d => d.Instructors)
        .HasForeignKey(i => i.DID)
        .OnDelete(DeleteBehavior.Restrict);
    

        modelBuilder
        .HasOne(i => i.Supervisor)
        .WithMany()
        .HasForeignKey(i => i.SupervisorId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

using System;
using Microsoft.EntityFrameworkCore;
using SchoolProject.Domain.Entities;
using SchoolProject.Infrastructure.Abstracts;
using SchoolProject.Infrastructure.InfrastructureBases;
using SchoolProject.Infrastructure.Persistence;

namespace SchoolProject.Infrastructure.Repositries;

public class InstructorRepositry : Repositry<Instructor>, IInstructorRepositry
{
    
    private readonly DbSet<Instructor> _instructors;
    public InstructorRepositry(AppDbContext context) : base(context)
    {
        _instructors = context.Set<Instructor>();
    }
}

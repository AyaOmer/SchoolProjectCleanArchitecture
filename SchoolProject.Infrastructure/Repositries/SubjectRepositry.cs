using System;
using Microsoft.EntityFrameworkCore;
using SchoolProject.Domain.Entities;
using SchoolProject.Infrastructure.Abstracts;
using SchoolProject.Infrastructure.InfrastructureBases;
using SchoolProject.Infrastructure.Persistence;

namespace SchoolProject.Infrastructure.Repositries;

public class SubjectRepositry: Repositry<Subject>, ISubjectRepositry
{

    private readonly DbSet<Subject> _subjects;
    public SubjectRepositry(AppDbContext context) : base(context)
    {
        _subjects = context.Set<Subject>();
    }
}

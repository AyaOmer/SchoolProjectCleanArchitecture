using System;
using Microsoft.EntityFrameworkCore;
using SchoolProject.Domain.Entities;
using SchoolProject.Infrastructure.Abstracts;
using SchoolProject.Infrastructure.InfrastructureBases;
using SchoolProject.Infrastructure.Persistence;

namespace SchoolProject.Infrastructure.Repositries;

public class DepartmentRepositry : Repositry<Department>, IDepartmentRepositry
{
    private readonly  DbSet<Department> _departments;
    
    public DepartmentRepositry(AppDbContext context) : base(context)
    {
        _departments = context.Set<Department>();
    }
}

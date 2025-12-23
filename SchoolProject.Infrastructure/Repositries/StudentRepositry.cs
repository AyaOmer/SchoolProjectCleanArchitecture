using System;
using Microsoft.EntityFrameworkCore;
using SchoolProject.Domain.Entities;
using SchoolProject.Infrastructure.Abstracts;
using SchoolProject.Infrastructure.InfrastructureBases;
using SchoolProject.Infrastructure.Persistence;

namespace SchoolProject.Infrastructure.Repositries;

public class StudentRepositry : Repositry<Student>,IStudentRepositry
{
    // Field
    private readonly DbSet<Student>_student;

    //constructor
    public StudentRepositry(AppDbContext context):base(context)
    {
        
        _student = context.Set<Student>();
    }

    //Handle Function
    public async Task<List<Student>> GetStudentListRepositry()
    {
        return await _student.Include(s=>s.Department).ToListAsync();
    }
}

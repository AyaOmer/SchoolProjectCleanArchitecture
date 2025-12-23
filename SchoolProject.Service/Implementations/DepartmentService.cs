using System;
using Microsoft.EntityFrameworkCore;
using SchoolProject.Domain.Entities;
using SchoolProject.Infrastructure.Abstracts;
using SchoolProject.Infrastructure.Repositries;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Service.Implementations;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepositry _departmentRepositry;

    public DepartmentService(IDepartmentRepositry departmentRepositry)
    {
        _departmentRepositry = departmentRepositry;
    }

    public async Task<Department> GetDepartmentByIdService(int id)
    {
        var department = await _departmentRepositry.GetTableNoTracking()
        .Where(x => x.DID.Equals(id))
        .Include(x => x.Instructors)
      //  .Include(x => x.Students)
        .Include(x => x.DepartmentSubjects).ThenInclude(x => x.Subjects)
        .Include(x => x.Manager).FirstOrDefaultAsync();

        return department;
    }
}

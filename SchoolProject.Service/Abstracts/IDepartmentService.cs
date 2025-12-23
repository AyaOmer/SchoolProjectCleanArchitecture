using System;
using SchoolProject.Domain.Entities;

namespace SchoolProject.Service.Abstracts;

public interface IDepartmentService
{
public Task<Department> GetDepartmentByIdService(int id);
}

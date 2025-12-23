using System;
using SchoolProject.Domain.Entities;
using SchoolProject.Infrastructure.InfrastructureBases;

namespace SchoolProject.Infrastructure.Abstracts;

public interface IStudentRepositry: IRepositry<Student>
{
 Task<List<Student>> GetStudentListRepositry();

}


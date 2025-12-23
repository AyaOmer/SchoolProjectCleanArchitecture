using System;
using System.ComponentModel.DataAnnotations;
using SchoolProject.Core.Wrappers;

namespace SchoolProject.Core.Features.Departments.DTOs;

public class DepartmentDto
{
    public int DID { get; set; }
    public  string ?DName { get; set; }
    public string? MangerName{ get; set; }
    public PaginatedResult<StudentInDepartmentDto>? StudentsInDepartment { get; set; }
   public List<InstructorInDepartmentDto>? InstructorsInDepartment { get; set; }
    public List<SubjectInDepartmentDto>? SubjectsInDepartment { get; set; }
}

public class StudentInDepartmentDto
{
    public int StudID { get; set; }
    public string? StudentName { get; set; }
    public StudentInDepartmentDto(int studID, string? studentName)
    {
        StudID = studID;
        StudentName = studentName;
    }
    
}
public class SubjectInDepartmentDto
{
    public int SubjectId { get; set; }
    public string? SubjectName { get; set; }
}
public class InstructorInDepartmentDto
{
    public int InsId { get; set; }
    public string? InstructorName { get; set; }
}
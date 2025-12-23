using System;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject.Core.Features.Students.Queries.Results;

public class GetStudentListResponse
{

    public int StudID { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required string DepartmentName { get; set; }

    public string? Phone { get; set; }
}

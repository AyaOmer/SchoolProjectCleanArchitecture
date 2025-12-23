using System;

namespace SchoolProject.Core.Features.Students.Queries.Results;

public class GetSingleStudentResponse
{ 
    public int StudID { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required string DepartmentName { get; set; }

    public string? Phone { get; set; }
}

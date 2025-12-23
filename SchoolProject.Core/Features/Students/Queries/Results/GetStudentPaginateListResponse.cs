using System;

namespace SchoolProject.Core.Features.Students.Queries.Results;

public class GetStudentPaginateListResponse
{
    public int StudID { get; set; }
    public  string NameEn { get; set; }
    public  string Address { get; set; }
    public  string DepartmentName { get; set; }
    public string? Phone { get; set; }
    public GetStudentPaginateListResponse(int studID, string name, 
    string address, string departmentName, string? phone)
    {
        StudID = studID;
        NameEn = name;
        Address = address;
        DepartmentName = departmentName;
        Phone = phone;
    }
}

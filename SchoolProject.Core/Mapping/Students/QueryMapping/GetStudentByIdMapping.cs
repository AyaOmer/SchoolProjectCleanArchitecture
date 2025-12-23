using System;
using SchoolProject.Core.Features.Students.Queries.Results;
using SchoolProject.Domain.Entities;

namespace SchoolProject.Core.Mapping.Students;

// public class GetStudentByIdMapping
public partial class  StudentProfile
{
    public void GetStudentByIdMapping()
    {
         CreateMap<Student,GetSingleStudentResponse>()
        .ForMember(d=>d.DepartmentName,s=>s.MapFrom(ss=>ss.Department != null ? ss.Department.DName : null))
        .ForMember(d=>d.Name,s=>s.MapFrom(ss=>ss.Localize(ss.NameAr,ss.NameEn)));

    }

}

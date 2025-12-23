using System;
using AutoMapper;
using SchoolProject.Core.Features.Departments.DTOs;
using SchoolProject.Domain.Entities;

namespace SchoolProject.Core.Mapping.Departments;

public class DepartmentProfile:Profile
{
    public DepartmentProfile()
    {
        CreateMap<Department,DepartmentDto>()
        .ForMember(d=>d.DName,opt=>opt.MapFrom(src=>src.DName))
        .ForMember(d=>d.DID,opt=>opt.MapFrom(src=>src.DID))
        .ForMember(d=>d.MangerName,opt=>opt.MapFrom(s=>s.Localize(s.Manager.ENameAr,s.Manager.ENameEn)))
       // .ForMember(d=>d.StudentsInDepartment,opt=>opt.MapFrom(s=>s.Students))
        .ForMember(d=>d.SubjectsInDepartment,opt=>opt.MapFrom(s=>s.DepartmentSubjects))
        .ForMember(d=>d.InstructorsInDepartment,opt=>opt.MapFrom(s=>s.Instructors));

        //  // 🔹 Student → StudentInDepartmentDto  ✅ FIX
        // CreateMap<Student, StudentInDepartmentDto>()
        //     .ForMember(d => d.StudID, opt => opt.MapFrom(src => src.StudID))
        //     .ForMember(d => d.StudentName,
        //         opt => opt.MapFrom(src =>
        //             src.Localize(src.NameAr, src.NameEn)));

                    // 🔹 Instructor → InstructorInDepartmentDto  ✅ FIX
        CreateMap<Instructor, InstructorInDepartmentDto>()
            .ForMember(d => d.InsId, opt => opt.MapFrom(src => src.InsId))
            .ForMember(d => d.InstructorName,
                opt => opt.MapFrom(src =>
                    src.Localize(src.ENameAr, src.ENameEn)));

        // 🔹 DepartmentSubject → SubjectInDepartmentDto (already good)
        CreateMap<DepartmentSubject, SubjectInDepartmentDto>()
            .ForMember(d => d.SubjectId, opt => opt.MapFrom(src => src.SubID))
            .ForMember(d => d.SubjectName, opt => opt.MapFrom(src => src.Subjects.SubjectName));

        

        CreateMap<CreateDepartmentDto,Department>();
        CreateMap<UpdateDepartmentDto,Department>();
    }

}

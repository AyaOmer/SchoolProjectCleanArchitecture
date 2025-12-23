using System;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.Domain.Entities;

namespace SchoolProject.Core.Mapping.Students;

// public class AddStudentCommandMapping
public partial class StudentProfile
{
    public void AddStudentCommandMapping()
    {
        CreateMap<AddStudentCommand, Student>()
        .ForMember(dest => dest.DID, opt => opt.MapFrom(src => src.DID));
    }

}

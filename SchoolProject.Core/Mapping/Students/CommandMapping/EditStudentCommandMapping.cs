using System;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.Domain.Entities;

namespace SchoolProject.Core.Mapping.Students;

public partial class StudentProfile
{
    public void EditStudentCommandMapping()
    {
        CreateMap<EditStudentCommand, Student>()
        .ForMember(dest => dest.DID, opt => opt.MapFrom(src => src.DID))
        .ForMember(dest => dest.StudID, opt => opt.MapFrom(src => src.Id));
    }

}

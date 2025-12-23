using System;

using MediatR;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Students.Queries.Results;
using SchoolProject.Domain.Entities;

namespace SchoolProject.Core.Features.Students.Queries.Models;

public class GetStudentByIdQuery : IRequest<Response<GetSingleStudentResponse>>
{
    public int Id { get; set; }
    public GetStudentByIdQuery(int id )
    {
        Id=id;
    }
}

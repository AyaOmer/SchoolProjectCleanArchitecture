using System;
using MediatR;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Students.Queries.Results;
using SchoolProject.Core.Wrappers;
using SchoolProject.Domain.Helpers;

namespace SchoolProject.Core.Features.Students.Queries.Models;

public class getStudentPaginatedListQuery : IRequest<PaginatedResult<GetStudentPaginateListResponse>>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public StudentEnum OrderBy { get; set; } = StudentEnum.StudID;
    public string? Search { get; set; }
}


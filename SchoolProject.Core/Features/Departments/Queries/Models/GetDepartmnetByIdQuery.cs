using System;
using MediatR;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Departments.DTOs;

namespace SchoolProject.Core.Features.Departments.Queries.Models;

public class GetDepartmnetByIdQuery:IRequest<Response<DepartmentDto>>
{
    public int Id { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
    public GetDepartmnetByIdQuery(int id, int pageNumber=1, int pageSize=10) => (Id, PageNumber, PageSize) = (id, pageNumber, pageSize);

}
using System;
using System.Linq.Expressions;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Departments.DTOs;
using SchoolProject.Core.Features.Departments.Queries.Models;
using SchoolProject.Core.Resources;
using SchoolProject.Core.Wrappers;
using SchoolProject.Domain.Entities;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Departments.Queries.Handlers;

public class DepartmentQueryHandler : ResponseHandler,
IRequestHandler<GetDepartmnetByIdQuery, Response<DepartmentDto>>
{
    #region Fields
    private readonly IDepartmentService _departmentService;
    private readonly IStudentService _studentService;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<SharedResources> _localizer;
    #endregion
    #region  Constructors
    public DepartmentQueryHandler(IStringLocalizer<SharedResources> localizer, IDepartmentService departmentService, IMapper mapper, IStudentService studentService) : base(localizer)
    {
        _departmentService = departmentService;
        _localizer = localizer;
        _mapper = mapper;
        _studentService = studentService;
    }

    #endregion
    #region Handle Function
    public async Task<Response<DepartmentDto>> Handle(GetDepartmnetByIdQuery request, CancellationToken cancellationToken)
    {
        var dept = await _departmentService.GetDepartmentByIdService(request.Id);
        if (dept == null)
            return NotFound<DepartmentDto>(_localizer[SharedResourcesKeys.NotFound]);

        var mapper = _mapper.Map<DepartmentDto>(dept);

        Expression<Func<Student, StudentInDepartmentDto>> expression = e =>
        new StudentInDepartmentDto(
        e.StudID,
        e.Localize(e.NameAr, e.NameEn));

        var students = _studentService.GetStudentByDepartmentIdQueryable(dept.DID);
        var paginatedList = await students.Select(expression).ToPaginateListAsync(request.PageNumber, request.PageSize);
        paginatedList.Meta = new
        {
            Count = paginatedList.Data.Count()
        };
        mapper.StudentsInDepartment = paginatedList;
        return Success(mapper, _localizer[SharedResourcesKeys.Success]);

    }
    #endregion



}

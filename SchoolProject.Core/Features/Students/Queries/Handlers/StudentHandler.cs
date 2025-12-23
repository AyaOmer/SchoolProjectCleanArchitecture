using System;
using System.Linq.Expressions;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Students.Queries.Models;
using SchoolProject.Core.Features.Students.Queries.Results;
using SchoolProject.Core.Resources;
using SchoolProject.Core.Wrappers;
using SchoolProject.Domain.Entities;
using SchoolProject.Infrastructure.Repositries;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Students.Queries.Handlers;

public class StudentHandler : ResponseHandler,
 IRequestHandler<GetStudentListQuery, Response<List<GetStudentListResponse>>>,
 IRequestHandler<GetStudentByIdQuery, Response<GetSingleStudentResponse>>,
 IRequestHandler<getStudentPaginatedListQuery, PaginatedResult<GetStudentPaginateListResponse>>
{
    #region Fields
    private readonly IStudentService _studentService;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<SharedResources> _localizer;


    #endregion
    #region  Constructors
    public StudentHandler(IStudentService studentService, IMapper mapper,
    IStringLocalizer<SharedResources> localizer) : base(localizer)
    {
        _studentService = studentService;
        _mapper = mapper;
        _localizer = localizer;
    }
    #endregion
    #region Handle Function
    #endregion
    public async Task<Response<List<GetStudentListResponse>>> Handle(GetStudentListQuery request, CancellationToken cancellationToken)
    {
        var students = await _studentService.GetStudentListAsync();
        var studentMapper = _mapper.Map<List<GetStudentListResponse>>(students);
        var res = Success(studentMapper);
        res.Meta = new
        {
            Count = studentMapper.Count()
        };
        return res;


    }

    public async Task<Response<GetSingleStudentResponse>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
    {
        var student = await _studentService.GetStudentByIdAsync(request.Id);
        if (student == null) NotFound<GetSingleStudentResponse>(_localizer[SharedResourcesKeys.NotFound]);
        var result = _mapper.Map<GetSingleStudentResponse>(student);
        return Success(result);
    }

    public async Task<PaginatedResult<GetStudentPaginateListResponse>> Handle
    (getStudentPaginatedListQuery request, CancellationToken cancellationToken)
    {
        Expression<Func<Student, GetStudentPaginateListResponse>> expression = e =>
        new GetStudentPaginateListResponse(
        e.StudID,
        e.Localize(e.NameAr,e.NameEn),
        e.Address,
        e.Department.DName,
        e.Phone);
        // var quaerble = _studentService.GetStudentQueryable();
        var filterq = _studentService.FilterStudentQuerable(request.OrderBy, request.Search);
        var paginatedList = await filterq.Select(expression).ToPaginateListAsync(request.PageNumber, request.PageSize);
        paginatedList.Meta = new
        {
            Count = paginatedList.Data.Count()
        };
        
        return paginatedList;
    }
}


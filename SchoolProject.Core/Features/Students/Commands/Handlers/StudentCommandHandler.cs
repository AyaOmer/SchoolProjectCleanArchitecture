using System;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Bases;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.Core.Resources;
using SchoolProject.Domain.Entities;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Students.Commands.Handlers;

public class StudentCommandHandler : ResponseHandler,
IRequestHandler<AddStudentCommand, Response<string>>,
IRequestHandler<EditStudentCommand, Response<string>>,
IRequestHandler<DeleteStudentCommand, Response<string>>
{
    #region Fields
    private readonly IStudentService _studentService;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<SharedResources> _localizer;

    #endregion
    #region  Constructors
    public StudentCommandHandler(IStudentService studentService,
     IMapper mapper, IStringLocalizer<SharedResources> localizer):base(localizer)
    {
        _studentService = studentService;
        _mapper = mapper;
        _localizer = localizer;
    }
    #endregion
    #region Handle Function
    public async  Task<Response<string>> Handle(AddStudentCommand request, CancellationToken cancellationToken)
    {
       var studentMapp=_mapper.Map<Student>(request);
       var Results= await _studentService.AddAsync(studentMapp);
     //  if (Results=="Exist")    return UnprocessableEntity<string>("Name Exists");
       if (Results=="Success")    return Created("");
       else return BadRequest<string>();


    }

    public  async  Task<Response<string>> Handle(EditStudentCommand request, CancellationToken cancellationToken)
    {  
        var student=  await _studentService.GetStudentByIdAsync(request.Id);
        if(student==null) return NotFound<string>("");
        var studentMapp=_mapper.Map(request,student);
        var result=await _studentService.EditAsync(studentMapp);
        if (result=="Success")    return Success((string)_localizer[SharedResourcesKeys.Updated]); 

       else  return BadRequest<string>();

    }

    public async  Task<Response<string>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
    {
       var student=  await _studentService.GetStudentByIdAsync(request.Id);
        if(student==null) return NotFound<string>("Student is not Found");
        var result = await _studentService.DeleteAsync(student);
        if (result=="Success")    return Deleted<string>($"Deleted Succesfully{request.Id}");
        return BadRequest<string>();
    }
    #endregion

}

using System;
using FluentValidation;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Students.Commands.Validations;

public class EditStudentValidatior:AbstractValidator<EditStudentCommand>
{
 private readonly IStudentService _studentService;

    public EditStudentValidatior(IStudentService studentService)
    {
        ApplyValidationRule();
        ApplyCustomValidationRule();
        _studentService = studentService;
    }

    public void ApplyValidationRule()
    {
        RuleFor(x => x.Name)
       .NotEmpty().WithMessage("{PropertyName}            fff must not be empty.")
       .MaximumLength(200).WithMessage("{PropertyName} must not exceed 200 characters.");

        RuleFor(x => x.Address)
        .NotEmpty().WithMessage("{PropertyName} must not be empty.")
        .MaximumLength(200).WithMessage("{PropertyName} must not exceed 200 characters.");

    }
    public void ApplyCustomValidationRule()
    {
        RuleFor(x=>x.Name).MustAsync(async(model,key,CancellationToken)=>!await _studentService.IsNameExistExcludeSelf(key,model.Id))
        .WithMessage(" Name Exist In database");
    }

}

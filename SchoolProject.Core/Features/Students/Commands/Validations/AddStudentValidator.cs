using System;
using System.Data;
using FluentValidation;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.Core.Resources;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Students.Commands.Validations;

public class AddStudentValidator : AbstractValidator<AddStudentCommand>
{
    private readonly IStudentService _studentService;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public AddStudentValidator(IStudentService studentService, IStringLocalizer<SharedResources> localizer)
    {
        ApplyValidationRule();
        ApplyCustomValidationRule();
        _studentService = studentService;
        _localizer = localizer;
    }

    public void ApplyValidationRule()
    {
        RuleFor(x => x.Name)
       .NotEmpty().WithMessage(_localizer[SharedResourcesKeys.NotEmpty])
       .MaximumLength(200).WithMessage("{PropertyName} must not exceed 200 characters.");

        RuleFor(x => x.Address)
        .NotEmpty().WithMessage("{PropertyName} must not be empty.")
        .MaximumLength(200).WithMessage("{PropertyName} must not exceed 200 characters.");

    }
    public void ApplyCustomValidationRule()
    {
        RuleFor(x=>x.Name).MustAsync(async(key,CancellationToken)=>!await _studentService.IsNameExist(key))
        .WithMessage(" Name Exist In database");
    }

}

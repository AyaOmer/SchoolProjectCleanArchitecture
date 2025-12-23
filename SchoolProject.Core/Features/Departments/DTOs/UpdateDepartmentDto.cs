using System;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject.Core.Features.Departments.DTOs;

public class UpdateDepartmentDto
{
    [StringLength(500)]
    [Required]
    public string? DName { get; set; }
    public int? InstructorManager { get; set; }
}

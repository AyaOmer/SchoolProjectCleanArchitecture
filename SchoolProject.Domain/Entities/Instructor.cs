using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SchoolProject.Domain.Commons;

namespace SchoolProject.Domain.Entities;

public class Instructor: GeneralLocalizableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    public int InsId { get; set; }
    public  string? ENameAr { get; set; }
    public  string? ENameEn { get; set; }
    public string? Address { get; set; }
    public  string? Position { get; set; }

    public int DID { get; set; }
    // [ForeignKey(nameof(DID))]
    public Department? Department { get; set; }

    public int? SupervisorId { get; set; }
    //[ForeignKey(nameof(SupervisorId))]
    public Instructor? Supervisor { get; set; }

    // public Department? DepartmentManager { get; set; }

    public ICollection<InstructorSubject>? InstructorSubjects { get; set; }
}

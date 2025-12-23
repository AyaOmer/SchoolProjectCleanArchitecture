using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;
using SchoolProject.Domain.Commons;

namespace SchoolProject.Domain.Entities;

public class Student : GeneralLocalizableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    public int StudID { get; set; }
    [StringLength(500)]

    public  string? NameAr { get; set; }
    [StringLength(500)]

    public  string? NameEn { get; set; }

    [StringLength(500)]
    public  string? Address { get; set; }

    [StringLength(500)]
    public string? Phone { get; set; }  

    public int? DID { get; set; }

    [ForeignKey(nameof(DID))]

    public virtual Department? Department { get; set; }
    public virtual ICollection<StudentSubject>? StudentSubjects { get; set; }
}

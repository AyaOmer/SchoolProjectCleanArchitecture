using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolProject.Domain.Entities;


public class Subject
{
    public Subject()
    {
        StudentsSubjects = new HashSet<StudentSubject>();
        DepartmetsSubjects = new HashSet<DepartmentSubject>();
    }

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    public int SubID { get; set; }

    [StringLength(500)]
    public  string? SubjectName { get; set; }

    public int? Period { get; set; }

    public virtual ICollection<StudentSubject>? StudentsSubjects { get; set; }
    
    public virtual ICollection<DepartmentSubject>? DepartmetsSubjects { get; set; }
}

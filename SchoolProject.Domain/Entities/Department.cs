using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SchoolProject.Domain.Commons;

namespace SchoolProject.Domain.Entities;

public class Department: GeneralLocalizableEntity
{
    public Department()
    {
        Students = new HashSet<Student>();
        DepartmentSubjects = new HashSet<DepartmentSubject>();
    }

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int DID { get; set; }

    [StringLength(500)]
    public  string ?DName { get; set; }
    public int? InstructorManager { get; set; }
    //  [ForeignKey(nameof(InstructorManager))]
    public Instructor? Manager { get; set; }


    public virtual ICollection<Student>? Students { get; set; }

    public virtual ICollection<DepartmentSubject>? DepartmentSubjects { get; set; }
    public virtual ICollection<Instructor>? Instructors { get; set; }

}


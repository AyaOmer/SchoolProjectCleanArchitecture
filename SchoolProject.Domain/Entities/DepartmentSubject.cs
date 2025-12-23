using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolProject.Domain.Entities;

public class DepartmentSubject
{
    //  public int DeptSubID { get; set; }
 
    public int DID { get; set; }
    
    public int SubID { get; set; }

    [ForeignKey(nameof(DID))]
    public virtual Department? Department { get; set; }

    [ForeignKey(nameof(SubID))]
    public virtual Subject? Subjects { get; set; }
}

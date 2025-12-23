using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolProject.Domain.Entities;

public class StudentSubject
{ 
    //public int StudSubID { get; set; }
    public int StudID { get; set; }
    public int SubID { get; set; }
    public decimal? Grade { get; set; }

    [ForeignKey(nameof(StudID))]
    public virtual Student? Student { get; set; }

    [ForeignKey(nameof(SubID))]
    public virtual Subject? Subject { get; set; }
}


using System;
using System.Collections.Generic;

namespace WebAPI1;

public partial class TbleDept
{
    public int DeptId { get; set; }

    public string DeptName { get; set; } = null!;

    public virtual ICollection<TblStudent> TblStudents { get; set; } = new List<TblStudent>();

    public virtual ICollection<TbleCourse> TbleCourses { get; set; } = new List<TbleCourse>();
}

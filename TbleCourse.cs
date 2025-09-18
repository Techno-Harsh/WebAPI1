using System;
using System.Collections.Generic;

namespace WebAPI1;

public partial class TbleCourse
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = null!;

    public int DeptId { get; set; }

    public virtual TbleDept Dept { get; set; } = null!;

    public virtual ICollection<TblStudent> TblStudents { get; set; } = new List<TblStudent>();
}

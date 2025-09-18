using System;
using System.Collections.Generic;

namespace WebAPI1;

public partial class TblStudent
{
    public int StudId { get; set; }

    public string StudeName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public int? DeptId { get; set; }

    public int? CourseId { get; set; }

    public virtual TbleCourse? Course { get; set; }

    public virtual TbleDept? Dept { get; set; }
}

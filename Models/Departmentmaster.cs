using System;
using System.Collections.Generic;

namespace CRMBackend.Models;

public partial class Departmentmaster
{
    public Guid Departmentid { get; set; }

    public int Departmentno { get; set; }

    public Guid? Parentdepartmentid { get; set; }

    public string? Departmentname { get; set; }

    public string? Departmentidentification { get; set; }

    public string? Departmenttype { get; set; }

    public string? Modifyby { get; set; }

    public DateTime? Modifydate { get; set; }

    public string? Modifyat { get; set; }

    public string? Createdby { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual ICollection<Departmentmaster> InverseParentdepartment { get; set; } = new List<Departmentmaster>();

    public virtual Departmentmaster? Parentdepartment { get; set; }
}

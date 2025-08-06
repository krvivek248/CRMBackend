using System;
using System.Collections.Generic;

namespace CRMBackend.TempModels;

public partial class Complaintype
{
    public int Complaintypesl { get; set; }

    public string Complaintype1 { get; set; } = null!;

    public bool Active { get; set; }

    public DateTime Createddate { get; set; }

    public string? Createdby { get; set; }

    public string? Createdat { get; set; }

    public string? Modifiedby { get; set; }

    public DateTime Modifieddate { get; set; }
}

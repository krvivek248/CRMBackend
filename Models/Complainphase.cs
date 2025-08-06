using System;
using System.Collections.Generic;

namespace CRMBackend.TempModels;

public partial class Complainphase
{
    public int Complainphasesl { get; set; }

    public string Complainphase1 { get; set; } = null!;

    public bool Active { get; set; }

    public DateTime Createddate { get; set; }

    public string? Createdby { get; set; }

    public string? Modifiedby { get; set; }

    public DateTime Modifieddate { get; set; }

    public string? Modifyat { get; set; }
}

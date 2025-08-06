using System;
using System.Collections.Generic;

namespace CRMBackend.TempModels;

public partial class Complaint
{
    public int Complainsl { get; set; }

    public string Complainid { get; set; } = null!;

    public DateTime Complaindatetime { get; set; }

    public string? Phonenumber { get; set; }

    public string? Customername { get; set; }

    public string? State { get; set; }

    public string? City { get; set; }

    public string? Address { get; set; }

    public int? Department { get; set; }

    public int? Complaintype { get; set; }

    public string? Othernotes { get; set; }

    public string Status { get; set; } = null!;

    public DateTime Createdate { get; set; }

    public Guid? Createdby { get; set; }

    public Guid? Modifyby { get; set; }

    public DateTime? Modifydate { get; set; }

    public int? Complainphase { get; set; }
}

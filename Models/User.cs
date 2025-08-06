using System;
using System.Collections.Generic;

namespace CRMBackend.Models;

public partial class User
{
    public Guid Userid { get; set; }

    public string Username { get; set; } = null!;

    public Guid Departmentid { get; set; }

    public string Password { get; set; } = null!;

    public DateTime? Lastlogin { get; set; }

    public bool? Isblocked { get; set; }

    public string? Modifyby { get; set; }

    public DateTime? Modifydate { get; set; }

    public string? Modifyat { get; set; }

    public string Role { get; set; }

    public string? Createdby { get; set; }

    public DateTime? Createdat { get; set; }
}

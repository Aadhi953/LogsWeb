using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Lookup
{
    public string? Field1 { get; set; }

    public string? Code { get; set; }

    public string? Details { get; set; }

    public bool? Check { get; set; }

    public string? Pass { get; set; }

    public string? Userid { get; set; }

    public string? CValue { get; set; }
}

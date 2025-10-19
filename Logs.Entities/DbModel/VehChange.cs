using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VehChange
{
    public double? Slno { get; set; }

    public string? Oldno { get; set; }

    public string? Newno { get; set; }
}

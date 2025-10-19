using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Reportfile
{
    public int Rfid { get; set; }

    public string? Rfreport { get; set; }

    public string? Rfrpttype1 { get; set; }

    public string? Rfrpttype2 { get; set; }

    public string? Rffilename { get; set; }

    public int? Cmpid { get; set; }
}

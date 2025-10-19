using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Manfact0001
{
    public DateTime? Date1 { get; set; }

    public long Orderno { get; set; }

    public decimal? Expense { get; set; }

    public string? Remarks { get; set; }

    public decimal? Netamt { get; set; }

    public string? Userid { get; set; }

    public string? Godown { get; set; }
}

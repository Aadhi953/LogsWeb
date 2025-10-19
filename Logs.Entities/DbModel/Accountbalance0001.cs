using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Accountbalance0001
{
    public string Code { get; set; } = null!;

    public string Head { get; set; } = null!;

    public decimal Opbalance { get; set; }

    public decimal Balance { get; set; }

    public string FinCode { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public string? CofinCode { get; set; }

    public int? Abid { get; set; }

    public string? OldHead { get; set; }
}

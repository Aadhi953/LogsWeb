using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwGetCashBalance
{
    public string? Branch { get; set; }

    public string Head { get; set; } = null!;

    public decimal Opbalance { get; set; }

    public decimal Balance { get; set; }

    public string FinCode { get; set; } = null!;

    public string? CofinCode { get; set; }
}

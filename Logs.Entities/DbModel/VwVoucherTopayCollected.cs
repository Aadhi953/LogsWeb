using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwVoucherTopayCollected
{
    public string? Reftype { get; set; }

    public int? Refid { get; set; }

    public string? BranchCode { get; set; }

    public string? FinCode { get; set; }

    public decimal Amount { get; set; }
}

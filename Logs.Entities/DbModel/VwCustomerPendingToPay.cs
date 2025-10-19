using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwCustomerPendingToPay
{
    public string? Customer { get; set; }

    public int? Custid { get; set; }

    public string? PayModeHead { get; set; }

    public string? PayModeCode { get; set; }

    public decimal? Balance { get; set; }

    public string? BranchCode { get; set; }
}

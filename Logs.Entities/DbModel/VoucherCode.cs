using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VoucherCode
{
    public string? Code { get; set; }

    public string? Bookcode { get; set; }

    public decimal? Amount { get; set; }

    public string? Fincode { get; set; }

    public string? Cofincode { get; set; }

    public string? Branchcode { get; set; }
}

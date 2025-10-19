using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VoucherDetail
{
    public long Vchrecno { get; set; }

    public string? Transtype { get; set; }

    public long Transno { get; set; }

    public string? Reftype { get; set; }

    public int? Refid { get; set; }

    public int? Refno { get; set; }

    public string? Reffincode { get; set; }

    public string? Refcofincode { get; set; }

    public decimal Amount { get; set; }

    public DateTime? Entrydate { get; set; }

    public string? FinCode { get; set; }

    public string? BranchCode { get; set; }

    public string? CompanyCode { get; set; }

    public string? Cofincode { get; set; }

    public int? Slno { get; set; }
}

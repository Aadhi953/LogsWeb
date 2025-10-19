using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Dodreceipt0001
{
    public int? RcptId { get; set; }

    public int? RcptNo { get; set; }

    public DateTime? RcptDate { get; set; }

    public int? DocketNo { get; set; }

    public int? DocketId { get; set; }

    public decimal? Dodamount { get; set; }

    public string? PayMode { get; set; }

    public string? ChequeNo { get; set; }

    public DateTime? ChequeDate { get; set; }

    public string? ChequeBank { get; set; }

    public string? Narration { get; set; }

    public string? BranchCode { get; set; }

    public string? FinCode { get; set; }
}

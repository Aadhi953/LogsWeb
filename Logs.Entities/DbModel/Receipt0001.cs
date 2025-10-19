using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Receipt0001
{
    public int? RcptId { get; set; }

    public int? RcptNo { get; set; }

    public DateTime? RcptDate { get; set; }

    public int? DocketNo { get; set; }

    public int? DocketId { get; set; }

    public decimal? FreightCharge { get; set; }

    public decimal? Hamali { get; set; }

    public decimal? OtherCharge { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? PayMode { get; set; }

    public string? ChequeNo { get; set; }

    public DateTime? ChequeDate { get; set; }

    public string? ChequeBank { get; set; }

    public string? Narration { get; set; }

    public string? BranchCode { get; set; }

    public string? FinCode { get; set; }

    public DateTime? RcptTime { get; set; }

    public string? PayModeCode { get; set; }

    public string? PayModeHead { get; set; }

    public bool? Temp { get; set; }

    public string? SessionId { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DeliveryReceipt0001
{
    public int RcptId { get; set; }

    public string? RcptType { get; set; }

    public int? RcptNo { get; set; }

    public DateTime? RcptDate { get; set; }

    public DateTime? RcptTime { get; set; }

    public int? DocketNo { get; set; }

    public int? DocketId { get; set; }

    public string? Custcode { get; set; }

    public string? Customer { get; set; }

    public decimal? FreightCharge { get; set; }

    public decimal? Hamali { get; set; }

    public decimal? StnryCharge { get; set; }

    public string? OtherChargeDesc { get; set; }

    public decimal? OtherCharge { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? PayMode { get; set; }

    public string? PayModeCode { get; set; }

    public string? PayModeHead { get; set; }

    public string? ChequeNo { get; set; }

    public DateTime? ChequeDate { get; set; }

    public string? ChequeBank { get; set; }

    public string? Narration { get; set; }

    public string? DeliveredTo { get; set; }

    public string? DelivToPhone { get; set; }

    public string? Idproof { get; set; }

    public string? IdproofNo { get; set; }

    public string? Remarks { get; set; }

    public string? BranchCode { get; set; }

    public string? FinCode { get; set; }

    public bool? Temp { get; set; }

    public string? SessionId { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }

    public string? Rcptseries { get; set; }

    public string? Bookbranch { get; set; }

    public string? Bookfincode { get; set; }

    public string? Bookacccode { get; set; }

    public string? Delacccode { get; set; }

    public string? Cofincode { get; set; }

    public int? CustId { get; set; }

    public string? ImpFrom { get; set; }

    public int? ImpId { get; set; }

    public string? RcptStatus { get; set; }
}

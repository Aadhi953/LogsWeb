using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Invoice0001
{
    public int InvId { get; set; }

    public string? InvoiceNoPrefix { get; set; }

    public string? Series { get; set; }

    public int? InvoiceNo { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public int? CustId { get; set; }

    public string? CustName { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public string? Remarks { get; set; }

    public decimal? TotalFreight { get; set; }

    public decimal? TotalDktAmt { get; set; }

    public decimal? TotalTaxAmount { get; set; }

    public decimal? GrandTotal { get; set; }

    public bool? IsCancelled { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModifyUser { get; set; }

    public DateTime? ModifyDate { get; set; }

    public string? BranchCode { get; set; }

    public string? FinCode { get; set; }

    public string? OldCustId { get; set; }
}

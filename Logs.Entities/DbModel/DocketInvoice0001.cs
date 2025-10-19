using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DocketInvoice0001
{
    public int DocketId { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public DateTime? InvoiceDate { get; set; }

    public decimal? InvoiceValue { get; set; }

    public string? EwayBillNo { get; set; }

    public DateTime? EwbexpDate { get; set; }

    public string Fincode { get; set; } = null!;
}

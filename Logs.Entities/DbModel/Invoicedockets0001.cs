using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Invoicedockets0001
{
    public int InvDktId { get; set; }

    public int? InvId { get; set; }

    public string? InvoiceNoPrefix { get; set; }

    public int? InvoiceNo { get; set; }

    public string? Series { get; set; }

    public int? SlNo { get; set; }

    public int? DocketId { get; set; }

    public int? DocketNo { get; set; }

    public decimal? Freight { get; set; }

    public decimal? DocketAmt { get; set; }

    public decimal? SerTaxPer { get; set; }

    public decimal? SerTaxAmt { get; set; }

    public decimal? TotalAmt { get; set; }

    public decimal? OtherCharge { get; set; }

    public decimal? Cgstamount { get; set; }

    public decimal? Sgstamount { get; set; }

    public decimal? Igstamount { get; set; }
}

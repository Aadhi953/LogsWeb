using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class PendingBill0001
{
    public string? Transtype { get; set; }

    public string? Series { get; set; }

    public string? Orginalseries { get; set; }

    public long? Orderno { get; set; }

    public DateTime Date1 { get; set; }

    public string? Custcode { get; set; }

    public double? Crdays { get; set; }

    public decimal? Billamt { get; set; }

    public string? Bill { get; set; }

    public decimal? Received { get; set; }

    public decimal? Balance { get; set; }

    public string? Status { get; set; }

    public string? Flag { get; set; }

    public decimal? Paid { get; set; }

    public string? Invno { get; set; }

    public DateTime? Invdate { get; set; }

    public string? Remarks { get; set; }

    public long? Modified { get; set; }

    public string? Modiuser { get; set; }

    public string? Userid { get; set; }

    public long Recno { get; set; }

    public string? FinCode { get; set; }
}

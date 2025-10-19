using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Voucher0001
{
    public DateTime Date1 { get; set; }

    public string? Bookcode { get; set; }

    public string? Code { get; set; }

    public string? Transtype { get; set; }

    public long Transno { get; set; }

    public string? Narration { get; set; }

    public decimal Amount { get; set; }

    public string? Series { get; set; }

    public long? Billno { get; set; }

    public bool? Cheque { get; set; }

    public string? Chqno { get; set; }

    public DateTime? Chqpassdate { get; set; }

    public DateTime? Chqdate { get; set; }

    public bool? Chqpassed { get; set; }

    public string? Userid { get; set; }

    public long? Modified { get; set; }

    public string? Modiuser { get; set; }

    public string? Reftranstype { get; set; }

    public long? Reftransno { get; set; }

    public string? Posting { get; set; }

    public long Recno { get; set; }

    public string? FinCode { get; set; }

    public string? BranchCode { get; set; }

    public string? CompanyCode { get; set; }

    public string? Vehicle { get; set; }

    public string? TripNo { get; set; }

    public int? TripId { get; set; }

    public string? Cofincode { get; set; }

    public int? Slno { get; set; }

    public string? Reffincode { get; set; }
}

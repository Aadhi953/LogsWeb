using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Computer1day
{
    public DateTime Date1 { get; set; }

    public string? Bookcode { get; set; }

    public string? Code { get; set; }

    public decimal Amount { get; set; }

    public bool? Cheque { get; set; }

    public long Transno { get; set; }

    public string? Chqno { get; set; }

    public DateTime? Chqdate { get; set; }

    public bool? Chqpassed { get; set; }

    public string? Narration { get; set; }

    public string? Series { get; set; }

    public long? Billno { get; set; }

    public DateTime? Chqpassdate { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwMonthlyPaymodewiseBooking
{
    public int? MonthYear { get; set; }

    public string? PaymentMode { get; set; }

    public decimal? Amount { get; set; }
}

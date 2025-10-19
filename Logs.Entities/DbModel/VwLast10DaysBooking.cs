using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwLast10DaysBooking
{
    public DateOnly? DocketDate { get; set; }

    public decimal? Amount { get; set; }
}

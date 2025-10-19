using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwDocketWaybillNo
{
    public int? DocketNo { get; set; }

    public int DocketId { get; set; }

    public string? WayBillNumber { get; set; }
}

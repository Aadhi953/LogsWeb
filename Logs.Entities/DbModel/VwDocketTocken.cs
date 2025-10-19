using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwDocketTocken
{
    public int? DocketNo { get; set; }

    public DateTime? DocketDate { get; set; }

    public string? PrivateMark { get; set; }

    public int? TotalPackets { get; set; }

    public int DocketId { get; set; }

    public int Gcid { get; set; }

    public string? Branchcode { get; set; }

    public string? Fincode { get; set; }
}

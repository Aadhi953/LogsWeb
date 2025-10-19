using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwDocketPacketSummary
{
    public int? DocketId { get; set; }

    public decimal? Length { get; set; }

    public decimal Breadth { get; set; }

    public decimal? Height { get; set; }

    public decimal? Cft { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Actualloadsheetdtls0001
{
    public int DktId { get; set; }

    public int? Alsid { get; set; }

    public int? SlNo { get; set; }

    public int? DocketNo { get; set; }

    public int? DocketId { get; set; }

    public decimal? Packet { get; set; }

    public decimal? Cft { get; set; }

    public decimal? Weight { get; set; }

    public string? RouteFrom { get; set; }

    public string? RouteTo { get; set; }

    public bool? Ddtruck { get; set; }

    public string? DeliveryBranch { get; set; }

    public string? MovetoBranch { get; set; }

    public decimal? StockPackets { get; set; }

    public decimal? StockWeight { get; set; }
}

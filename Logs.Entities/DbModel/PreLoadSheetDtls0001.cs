using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class PreLoadSheetDtls0001
{
    public int Id { get; set; }

    public int PlsId { get; set; }

    public int PlsNo { get; set; }

    public int? DocketId { get; set; }

    public int? DocketNo { get; set; }

    public decimal? Packet { get; set; }

    public decimal? Cft { get; set; }

    public decimal? Weight { get; set; }

    public string? RouteFrom { get; set; }

    public string? RouteTo { get; set; }
}

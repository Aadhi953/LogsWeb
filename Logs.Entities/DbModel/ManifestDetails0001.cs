using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class ManifestDetails0001
{
    public int Mdid { get; set; }

    public int? ManId { get; set; }

    public int? ManNo { get; set; }

    public int? DocketNo { get; set; }

    public int? DocketId { get; set; }

    public decimal? Packet { get; set; }

    public decimal? Cft { get; set; }

    public decimal? Weight { get; set; }

    public string? FromStation { get; set; }

    public string? ToStation { get; set; }

    public string? DelStation { get; set; }

    public bool? Ddtruck { get; set; }
}

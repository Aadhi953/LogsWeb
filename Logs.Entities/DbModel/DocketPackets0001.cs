using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DocketPackets0001
{
    public int Dpid { get; set; }

    public int? DocketId { get; set; }

    public int? Slno { get; set; }

    public string? Packetype { get; set; }

    public int? Nos { get; set; }

    public string? Unit { get; set; }

    public string? UnitId { get; set; }

    public decimal? Unitratio { get; set; }

    public decimal? Length { get; set; }

    public decimal Breadth { get; set; }

    public decimal? Height { get; set; }

    public decimal? Cftratio { get; set; }

    public decimal? TotWeight { get; set; }

    public string? Content { get; set; }

    public decimal? Rate { get; set; }

    public decimal? Amount { get; set; }

    public string? Description { get; set; }

    public decimal? ActualVolume { get; set; }

    public decimal? ChargedVolume { get; set; }

    public decimal? ActualWeightUnit { get; set; }

    public decimal? ChargedWeightUnit { get; set; }

    public decimal? ActualWeightTotal { get; set; }

    public decimal? ChargedWeightTotal { get; set; }

    public decimal? LitreUnit { get; set; }

    public decimal? LitreTotal { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class TruckUnloadDetails0001
{
    public int Tusdetid { get; set; }

    public int? Tusid { get; set; }

    public int? SlNo { get; set; }

    public int? Docketid { get; set; }

    public int? Docketno { get; set; }

    public string? ConsignorName { get; set; }

    public string? ConsigneeName { get; set; }

    public int? TotalPackets { get; set; }

    public int? RcvdPackets { get; set; }

    public int? TotalWeight { get; set; }

    public int? RcvdWeight { get; set; }

    public string? Content { get; set; }

    public int? DamagedPkts { get; set; }

    public decimal? DamagedValue { get; set; }

    public int? FoundPackets { get; set; }
}

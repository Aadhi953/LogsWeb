using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class MissingDocketsFound
{
    public int Dfid { get; set; }

    public DateTime? Dfdate { get; set; }

    public int? DocketId { get; set; }

    public int? DocketNo { get; set; }

    public int? Tusid { get; set; }

    public string? TusBranchCode { get; set; }

    public int? FoundPackets { get; set; }

    public string? BranchCode { get; set; }

    public string? UserId { get; set; }

    public DateTime? Entrydate { get; set; }
}

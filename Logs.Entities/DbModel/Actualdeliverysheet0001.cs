using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Actualdeliverysheet0001
{
    public int Adsid { get; set; }

    public int? Adsno { get; set; }

    public DateTime? Adsdate { get; set; }

    public decimal? Distance { get; set; }

    public decimal? EstTime { get; set; }

    public decimal? Packet { get; set; }

    public decimal? Cft { get; set; }

    public decimal? Weight { get; set; }

    public string? FinCode { get; set; }

    public string? BranchCode { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }

    public int? Pdsid { get; set; }

    public int? Pdsno { get; set; }
}

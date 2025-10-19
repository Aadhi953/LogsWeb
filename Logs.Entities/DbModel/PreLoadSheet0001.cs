using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class PreLoadSheet0001
{
    public int Id { get; set; }

    public int PlsNo { get; set; }

    public DateTime? Date1 { get; set; }

    public int? RouteNo { get; set; }

    public string? RouteFrom { get; set; }

    public string? RouteTo { get; set; }

    public decimal? Distance { get; set; }

    public decimal? EstTime { get; set; }

    public decimal? Packet { get; set; }

    public decimal? Cft { get; set; }

    public decimal? Weight { get; set; }

    public int? TotDockets { get; set; }

    public string? FinCode { get; set; }

    public string? BranchCode { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }
}

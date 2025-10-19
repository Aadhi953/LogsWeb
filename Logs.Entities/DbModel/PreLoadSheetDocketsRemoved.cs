using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class PreLoadSheetDocketsRemoved
{
    public int PlsdetId { get; set; }

    public int PlsId { get; set; }

    public int PlsNo { get; set; }

    public int? SlNo { get; set; }

    public bool? Ddst { get; set; }

    public int? DocketId { get; set; }

    public int? DocketNo { get; set; }

    public string? ToStation { get; set; }

    public string? DeliveryBranch { get; set; }

    public string? UnloadAt { get; set; }

    public int? StockPackets { get; set; }

    public decimal? StockWeight { get; set; }

    public decimal? StockCft { get; set; }

    public int? TotalPackets { get; set; }

    public decimal? TotalWeight { get; set; }

    public decimal? TotalCft { get; set; }

    public string? RemovalReason { get; set; }

    public string? RemoveRemarks { get; set; }

    public string? RemovedUserId { get; set; }

    public DateTime? RemovedDate { get; set; }
}

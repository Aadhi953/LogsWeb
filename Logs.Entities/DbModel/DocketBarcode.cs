using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DocketBarcode
{
    public int DbcId { get; set; }

    public int DbcDocketId { get; set; }

    public int DbcDocketNo { get; set; }

    public int? DbcDpid { get; set; }

    public int DbcPacketSlNo { get; set; }

    public int DbcSlNo { get; set; }

    public int? DbcTotalNo { get; set; }

    public string DbcBarcode { get; set; } = null!;

    public string? DbcGodown { get; set; }

    public string? DbcStatus { get; set; }

    public string? DbcActStatus { get; set; }

    public string? DbcRemarks { get; set; }
}

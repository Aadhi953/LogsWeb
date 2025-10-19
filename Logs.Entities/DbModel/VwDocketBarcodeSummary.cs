using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwDocketBarcodeSummary
{
    public int DbcDocketNo { get; set; }

    public int DbcDocketId { get; set; }

    public string? DbcGodown { get; set; }

    public string? DbcActStatus { get; set; }

    public long? StockPackets { get; set; }
}

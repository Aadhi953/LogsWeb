using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class TruckArrivalDetails0001
{
    public int Tasdetid { get; set; }

    public int? Tasid { get; set; }

    public int? SlNo { get; set; }

    public int? Docketid { get; set; }

    public int? Docketno { get; set; }

    public string? ConsignorName { get; set; }

    public string? ConsigneeName { get; set; }

    public int? TotalPackets { get; set; }

    public string? Content { get; set; }

    public string? PaymentMode { get; set; }
}

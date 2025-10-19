using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Stock0001
{
    public string? Itemcode { get; set; }

    public string? Itemname { get; set; }

    public string? Godown { get; set; }

    public string? Showroom { get; set; }

    public decimal? Qty { get; set; }

    public long Recno { get; set; }
}

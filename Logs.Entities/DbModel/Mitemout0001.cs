using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Mitemout0001
{
    public DateTime? Date1 { get; set; }

    public long Orderno { get; set; }

    public string? Itemcode { get; set; }

    public string? Itemname { get; set; }

    public decimal? Qty { get; set; }

    public decimal? Rqty { get; set; }

    public decimal? Price { get; set; }

    public decimal? Amount { get; set; }

    public DateTime? Packdate { get; set; }

    public DateTime? Expdate { get; set; }

    public decimal? Mrp { get; set; }

    public long Recno { get; set; }

    public string? Unit { get; set; }

    public string? Unitid { get; set; }

    public decimal? Unitvalue { get; set; }

    public string? Godown { get; set; }
}

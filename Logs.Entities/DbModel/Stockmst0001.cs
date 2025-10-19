using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Stockmst0001
{
    public string Itemcode { get; set; } = null!;

    public string? Itemname { get; set; }

    public decimal? Rprofit1 { get; set; }

    public decimal? Rprofit2 { get; set; }

    public decimal? Rprofit3 { get; set; }

    public decimal? Rprofit1Per { get; set; }

    public decimal? Rprofit2Per { get; set; }

    public decimal? Rprofit3Per { get; set; }

    public string? Pricerel { get; set; }

    public string? Itemtype { get; set; }

    public decimal? Qty { get; set; }

    public decimal? Lc { get; set; }

    public decimal? OLc { get; set; }

    public string? Eancode { get; set; }

    public decimal? Mrp { get; set; }

    public decimal? Opstock { get; set; }

    public decimal? Oplc { get; set; }

    public string? Suppcode { get; set; }

    public string? Groupcode { get; set; }

    public string? Subgroup { get; set; }

    public string? Brand { get; set; }

    public string? Product { get; set; }

    public decimal? Reorder { get; set; }

    public string? Location { get; set; }

    public string? Userid { get; set; }

    public decimal? Package { get; set; }

    public string? Unitid { get; set; }

    public string? Unit { get; set; }

    public string? Multiunit { get; set; }

    public string? Billname { get; set; }

    public string? Commonid { get; set; }

    public string? Commonunit { get; set; }

    public decimal? Value { get; set; }

    public decimal? Minqty { get; set; }

    public decimal? Maxqty { get; set; }

    public string? Commodity { get; set; }

    public string? Schedule { get; set; }

    public decimal? Taxper { get; set; }

    public decimal? Purchprice { get; set; }

    public string? Pass { get; set; }

    public string? Finalize { get; set; }

    public string? Lccode { get; set; }

    public DateTime? Date1 { get; set; }

    public byte[]? Photo { get; set; }

    public long Recno { get; set; }
}

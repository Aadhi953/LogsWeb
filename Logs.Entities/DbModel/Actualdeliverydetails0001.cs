using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Actualdeliverydetails0001
{
    public int Addid { get; set; }

    public int? Adsid { get; set; }

    public int? DocketId { get; set; }

    public int? DocketNo { get; set; }

    public bool? Delivered { get; set; }

    public string? DelTime { get; set; }

    public int? Attempt { get; set; }

    public string? UnDelReason { get; set; }

    public string? Crno { get; set; }

    public int? Crid { get; set; }

    public decimal? UnloadingCharge { get; set; }
}

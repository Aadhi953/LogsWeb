using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Routedetails0001
{
    public int Id { get; set; }

    public int RouteNo { get; set; }

    public string? Station { get; set; }

    public decimal? Rate { get; set; }

    public decimal? Ddrate { get; set; }

    public decimal? Distance { get; set; }

    public decimal? EstTime { get; set; }

    public int? SlNo { get; set; }
}

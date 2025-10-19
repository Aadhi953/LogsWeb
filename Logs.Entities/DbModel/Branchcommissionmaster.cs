using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Branchcommissionmaster
{
    public int Bcid { get; set; }

    public string? Commissiontype { get; set; }

    public string? Statecode { get; set; }

    public decimal? Ddcommission { get; set; }

    public decimal? Gdcommission { get; set; }

    public decimal? Ftlcommission { get; set; }

    public bool? Bcactive { get; set; }

    public string? Bookstatecode { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Predeliverysheet0001
{
    public int Pdsid { get; set; }

    public int? Pdsno { get; set; }

    public DateTime? Pdsdate { get; set; }

    public int? Alsid { get; set; }

    public string? Vehicle { get; set; }

    public decimal? Capacity { get; set; }

    public int? Packets { get; set; }

    public int? Dockets { get; set; }

    public decimal? Weight { get; set; }

    public string? Driver { get; set; }

    public string? License { get; set; }

    public string? FinCode { get; set; }

    public string? BranchCode { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }
}

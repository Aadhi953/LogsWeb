using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwTrialBalanceCo
{
    public string? Cofincode { get; set; }

    public string? Code { get; set; }

    public string? Head { get; set; }

    public decimal Opbal { get; set; }

    public string OpBalDrCr { get; set; } = null!;

    public decimal? Debit { get; set; }

    public decimal? Credit { get; set; }

    public decimal? Balance { get; set; }

    public string BalDrCr { get; set; } = null!;
}

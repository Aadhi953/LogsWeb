using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Dispatch0001
{
    public int Tdid { get; set; }

    public int? Tdno { get; set; }

    public int? Thcid { get; set; }

    public int? Thcno { get; set; }

    public DateTime? Tddate { get; set; }

    public DateTime? Tdtime { get; set; }

    public string? Vehicle { get; set; }

    public string? BranchCode { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }
}

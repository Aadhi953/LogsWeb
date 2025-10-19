using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Releaseholdon0001
{
    public int RhId { get; set; }

    public DateTime? ReleaseDate { get; set; }

    public int? Slno { get; set; }

    public int? DocketNo { get; set; }

    public DateTime? HoldDate { get; set; }

    public string? Reason { get; set; }

    public string? Comments { get; set; }

    public bool? Selectchk { get; set; }

    public string? FinCode { get; set; }

    public string? BranchCode { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Holdon0001
{
    public int HoId { get; set; }

    public int? HoldNo { get; set; }

    public DateTime? HoldDate { get; set; }

    public int? DocketId { get; set; }

    public int? DocketNo { get; set; }

    public string? Reason { get; set; }

    public string? FinCode { get; set; }

    public string? BranchCode { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class OverheadExpenseMaster
{
    public int OverheadExpenseMasterId { get; set; }

    public string DockNo { get; set; } = null!;

    public DateOnly DockDate { get; set; }

    public DateOnly ToDate { get; set; }

    public string Branch { get; set; } = null!;

    public DateOnly? FromDate { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }

    public virtual ICollection<OverheadExpenseCost> OverheadExpenseCosts { get; set; } = new List<OverheadExpenseCost>();
}

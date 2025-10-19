using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class OverheadExpenseCost
{
    public int OverheadExpenseCostsId { get; set; }

    public int OverheadExpenseMasterId { get; set; }

    public string Type { get; set; } = null!;

    public decimal Amount { get; set; }

    public virtual OverheadExpenseMaster OverheadExpenseMaster { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class StandardCostDetail
{
    public int ScdDetailId { get; set; }

    public int ScmId { get; set; }

    public string ScdFromRegion { get; set; } = null!;

    public string ScdToRegion { get; set; } = null!;

    public decimal ScdAmountPerWeight { get; set; }

    public decimal ScdAmountPerCft { get; set; }

    public virtual StandardCostMaster Scm { get; set; } = null!;
}

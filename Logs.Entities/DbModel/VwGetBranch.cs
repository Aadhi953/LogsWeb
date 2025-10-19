using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwGetBranch
{
    public string BranchCode { get; set; } = null!;

    public string? BranchName { get; set; }
}

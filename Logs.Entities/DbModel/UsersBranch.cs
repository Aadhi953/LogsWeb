using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class UsersBranch
{
    public int UbId { get; set; }

    public int? UbUserKey { get; set; }

    public string? UbBranchCode { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class UserLevel
{
    public int UlId { get; set; }

    public string? UlName { get; set; }

    public string? UlType { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwGetGroup
{
    public string Code { get; set; } = null!;

    public string? Head { get; set; }
}

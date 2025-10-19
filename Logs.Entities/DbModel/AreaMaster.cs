using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class AreaMaster
{
    public string Areacode { get; set; } = null!;

    public string? Areaname { get; set; }

    public string? CompanyCode { get; set; }

    public string? Zonecode { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class VwPendingAlsveh
{
    public string? Vehicle { get; set; }

    public int? RouteNo { get; set; }

    public string? RouteDtls { get; set; }

    public string? BranchCode { get; set; }

    public string? RouteFrom { get; set; }

    public string? RouteTo { get; set; }

    public string? Driver { get; set; }

    public string? License { get; set; }

    public DateTime? Date { get; set; }

    public string? Fincode { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class ErrorLog1
{
    public string? DocName { get; set; }

    public string? DocNo { get; set; }

    public DateTime? LogDate { get; set; }

    public string? LogAction { get; set; }

    public string? LogError { get; set; }

    public string? FinCode { get; set; }

    public string? Branchcode { get; set; }

    public string? UserId { get; set; }
}

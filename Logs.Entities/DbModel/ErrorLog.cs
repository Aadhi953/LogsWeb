using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class ErrorLog
{
    public int ErrLogId { get; set; }

    public string? ErrDocument { get; set; }

    public string? ErrEvent { get; set; }

    public string? ErrSubEvent { get; set; }

    public string? ErrHresult { get; set; }

    public string? ErrMessage { get; set; }

    public string? ErrStackTrace { get; set; }

    public DateTime? ErrEntryDate { get; set; }

    public string? ErrSessionId { get; set; }
}

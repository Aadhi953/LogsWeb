using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DocumentLog
{
    public int LogId { get; set; }

    public string? DocumentName { get; set; }

    public long? DocId { get; set; }

    public string? DocType { get; set; }

    public string? DocNo { get; set; }

    public string? LogAction { get; set; }

    public DateTime? LogDate { get; set; }

    public string? LogUser { get; set; }

    public string? LogReason { get; set; }

    public string? ReferenceNo1 { get; set; }

    public string? ReferenceNo2 { get; set; }

    public string? Remarks { get; set; }
}

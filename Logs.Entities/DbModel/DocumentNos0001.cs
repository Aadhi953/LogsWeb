using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DocumentNos0001
{
    public int DocId { get; set; }

    public string Docname { get; set; } = null!;

    public DateTime? Date1 { get; set; }

    public int? BookNo { get; set; }

    public int? StartNo { get; set; }

    public int? EndNo { get; set; }

    public string? BranchCode { get; set; }

    public string? Series { get; set; }

    public bool? IsCurrentBook { get; set; }
}

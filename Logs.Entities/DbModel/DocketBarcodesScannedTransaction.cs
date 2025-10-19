using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DocketBarcodesScannedTransaction
{
    public int? DocId { get; set; }

    public int? DocNo { get; set; }

    public string? DocType { get; set; }

    public string? Barcodes { get; set; }

    public DateTime? Entrydate { get; set; }

    public string? BranchCode { get; set; }

    public bool? IsDeleted { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class ActualLoadSheetBarcode
{
    public int AlbId { get; set; }

    public int? AlsId { get; set; }

    public int? DocketNo { get; set; }

    public string? Barcode { get; set; }

    public bool? Loaded { get; set; }

    public string? Remarks { get; set; }

    public string? AddType { get; set; }
}

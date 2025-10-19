using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class TruckUnloadSheetBarcode
{
    public int TubId { get; set; }

    public int? TusId { get; set; }

    public int? DocketNo { get; set; }

    public string? Barcode { get; set; }

    public bool? Loaded { get; set; }

    public bool? UnLoaded { get; set; }

    public string? Remarks { get; set; }

    public string? AddType { get; set; }
}

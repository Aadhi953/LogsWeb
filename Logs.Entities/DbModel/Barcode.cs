using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Barcode
{
    public int BcId { get; set; }

    public string? BcName { get; set; }

    public string? BcSize { get; set; }

    public int? BcNoLabels { get; set; }

    public string? BcText { get; set; }
}

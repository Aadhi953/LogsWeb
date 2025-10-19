using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DocketTransfer0001
{
    public int Dtid { get; set; }

    public int Dtno { get; set; }

    public DateTime Dtdate { get; set; }

    public string? TransferFrom { get; set; }

    public string? TransferTo { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }
}

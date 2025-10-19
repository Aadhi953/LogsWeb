using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Pickup0001
{
    public int Vaid { get; set; }

    public int Vano { get; set; }

    public DateTime? VaDate { get; set; }

    public int? DocketId { get; set; }

    public int? DocketNo { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModifyUser { get; set; }

    public DateTime? ModifyDate { get; set; }

    public string? BranchCode { get; set; }

    public string? CancelReason { get; set; }

    public string? CancelUser { get; set; }

    public DateTime? CancelDate { get; set; }

    public string? Fincode { get; set; }

    public string? RcptNo { get; set; }
}

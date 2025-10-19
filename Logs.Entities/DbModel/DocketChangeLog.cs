using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DocketChangeLog
{
    public int DclId { get; set; }

    public int? DclDocketId { get; set; }

    public int? DclDocketNo { get; set; }

    public string? DclChange { get; set; }

    public string? DclOldValue { get; set; }

    public string? DclNewValue { get; set; }

    public string? DclRemarks { get; set; }

    public string? DclUserId { get; set; }

    public DateTime? DclChangeDate { get; set; }

    public string? BranchCode { get; set; }
}

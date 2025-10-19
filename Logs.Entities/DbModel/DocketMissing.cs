using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DocketMissing
{
    public int MdId { get; set; }

    public int? MdDocketId { get; set; }

    public int? MdDocketNo { get; set; }

    public string? MdBarcode { get; set; }

    public string? MdStatus { get; set; }

    public string? MdDocType { get; set; }

    public int? MdDocId { get; set; }

    public DateTime? MdDate { get; set; }

    public string? BranchCode { get; set; }

    public string? MdRemarks { get; set; }

    public bool? MdFound { get; set; }

    public DateTime? FoundDate { get; set; }

    public string? FoundBranchCode { get; set; }

    public string? FoundDocument { get; set; }

    public int? FoundDocId { get; set; }

    public string? FoundUser { get; set; }

    public string? FoundEntryUser { get; set; }

    public DateTime? FoundEntrydate { get; set; }

    public string? FoundRemarks { get; set; }

    public bool? MdClosed { get; set; }
}

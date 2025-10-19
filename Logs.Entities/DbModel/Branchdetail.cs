using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Branchdetail
{
    public int Bid { get; set; }

    public string BranchCode { get; set; } = null!;

    public string? CompCode { get; set; }

    public string? BranchName { get; set; }

    public string? Address1 { get; set; }

    public string? Address2 { get; set; }

    public string? Address3 { get; set; }

    public string? Address4 { get; set; }

    public string? Phone { get; set; }

    public string? Fax { get; set; }

    public string? Email { get; set; }

    public string? InChargeUserId { get; set; }

    public string? InCharge { get; set; }

    public string? ContactNo { get; set; }

    public string? BranchType { get; set; }

    public string? DistrictCode { get; set; }

    public string? District { get; set; }

    public string? StateCode { get; set; }

    public string? State { get; set; }

    public string? PinCode { get; set; }

    public string? ZoneCode { get; set; }

    public string? Zone { get; set; }

    public string? AreaCode { get; set; }

    public string? Area { get; set; }

    public string? AccCode { get; set; }

    public bool? Allowfoc { get; set; }

    public string? GodownId { get; set; }

    public bool? BarcodeScan { get; set; }

    public DateTime? ScanStartDate { get; set; }

    public bool? Active { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }
}

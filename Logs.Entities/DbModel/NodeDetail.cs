using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class NodeDetail
{
    public int MchId { get; set; }

    public string? MchName { get; set; }

    public string? MchMacid { get; set; }

    public string? MchIp { get; set; }

    public string? MchProcessorId { get; set; }

    public string? MchHddId { get; set; }

    public string? MchBoardId { get; set; }

    public string? MchOs { get; set; }

    public string? MchSerialCode { get; set; }

    public bool? MchTrialRequested { get; set; }

    public DateTime? MchTrialRequestDate { get; set; }

    public bool? MchActivationRequested { get; set; }

    public DateTime? MchActivationRequestDate { get; set; }

    public bool? MchActivated { get; set; }

    public string? MchActivationKey { get; set; }

    public DateTime? MchActivatedDate { get; set; }

    public bool? MchTrial { get; set; }

    public DateTime? MchTrialStartedDate { get; set; }

    public int? MchTrialDays { get; set; }

    public DateTime? MchLastLogin { get; set; }

    public int? MchLastUserKey { get; set; }

    public bool? MchActive { get; set; }

    public string? MchRemarks { get; set; }

    public string? BranchCode { get; set; }

    public string? CmpCode { get; set; }

    public DateTime? EntryDate { get; set; }
}

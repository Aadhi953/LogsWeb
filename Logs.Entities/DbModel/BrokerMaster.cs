using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class BrokerMaster
{
    public int BrokerId { get; set; }

    public string? BrokerName { get; set; }

    public string? Address1 { get; set; }

    public string? Address2 { get; set; }

    public string? Address3 { get; set; }

    public string? Address4 { get; set; }

    public string? ContactNo { get; set; }

    public string? Email { get; set; }

    public string? Photo { get; set; }

    public string? BranchCode { get; set; }
}

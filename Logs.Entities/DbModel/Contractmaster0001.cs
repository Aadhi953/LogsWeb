using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Contractmaster0001
{
    public int Ctid { get; set; }

    public string? Prefix { get; set; }

    public int? ContractNo { get; set; }

    public string? Customer { get; set; }

    public string? CustCode { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ValidUpto { get; set; }

    public decimal? DocketCharge { get; set; }

    public decimal? Ddcharge { get; set; }

    public decimal? CftRatio { get; set; }

    public string? Remarks { get; set; }

    public decimal? MinFreight { get; set; }

    public string? BranchCode { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }

    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public bool? InclLoading { get; set; }

    public decimal? MinUnitWeight { get; set; }

    public bool? Ownerrisk { get; set; }
}

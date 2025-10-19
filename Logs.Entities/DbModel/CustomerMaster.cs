using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class CustomerMaster
{
    public int CustId { get; set; }

    public string? AccCode { get; set; }

    public string? CustName { get; set; }

    public string? CustType { get; set; }

    public bool? AllowCredit { get; set; }

    public string? CreditAllowedBy { get; set; }

    public DateTime? CreditAllowedOn { get; set; }

    public decimal CreditLimit { get; set; }

    public int? CreditDays { get; set; }

    public string? Address { get; set; }

    public string? Area { get; set; }

    public string? Statecode { get; set; }

    public string? State { get; set; }

    public string? PinCode { get; set; }

    public string? WhatsAppNumber { get; set; }

    public string? Mobile { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Web { get; set; }

    public string? Remarks { get; set; }

    public string? Userid { get; set; }

    public string? ContactPerson { get; set; }

    public string? Gstin { get; set; }

    public string? StationCode { get; set; }

    public string? BranchCode { get; set; }

    public string? CompanyCode { get; set; }

    public DateTime? EntryDate { get; set; }
}

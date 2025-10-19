using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class PbillSub0001
{
    public string? CustCode { get; set; }

    public string? Series { get; set; }

    public string? Orginalseries { get; set; }

    public long BillNo { get; set; }

    public string? BillFrom { get; set; }

    public decimal BillAmount { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal AmountGiven { get; set; }

    public decimal Balance { get; set; }

    public string? Status { get; set; }

    public DateTime? DateOfPay { get; set; }

    public long TransNo { get; set; }

    public string? TransType { get; set; }

    public string? Flag { get; set; }

    public decimal Paid { get; set; }

    public string? Invno { get; set; }

    public DateTime? Invdate { get; set; }

    public long? Modified { get; set; }

    public string? Modiuser { get; set; }

    public string? Userid { get; set; }

    public long Recno { get; set; }

    public string? Fincode { get; set; }
}

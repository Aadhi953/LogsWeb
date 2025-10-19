using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class FuelExpense
{
    public int? Feid { get; set; }

    public int? Feno { get; set; }

    public DateTime? Fedate { get; set; }

    public string? FetruckNo { get; set; }

    public string? Feaccount { get; set; }

    public string? Fedriver { get; set; }

    public decimal? Fekm { get; set; }

    public decimal? Feamount { get; set; }

    public decimal? Fequantity { get; set; }

    public string? Feremarks { get; set; }

    public decimal? FepreKm { get; set; }

    public decimal? FepreQuantity { get; set; }

    public string? FinCode { get; set; }

    public string? BranchCode { get; set; }

    public string? CompanyCode { get; set; }

    public string? EntryUserId { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUserId { get; set; }

    public DateTime? ModiDate { get; set; }

    public string? FeexpAccount { get; set; }

    public decimal? Femileage { get; set; }
}

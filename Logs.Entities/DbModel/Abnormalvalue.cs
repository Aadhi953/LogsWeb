using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Abnormalvalue
{
    public int Alid { get; set; }

    public string? Altype { get; set; }

    public string? Alpage { get; set; }

    public int? Pageid { get; set; }

    public string? Field { get; set; }

    public string? Normalvalue { get; set; }

    public string? Enteredvalue { get; set; }

    public string? Remarks { get; set; }

    public DateTime? Entrydate { get; set; }

    public string? Entryuserid { get; set; }

    public string? Entryuser { get; set; }

    public string? Cmpcode { get; set; }

    public string? Branchcode { get; set; }

    public string? Fincode { get; set; }

    public bool? IsRead { get; set; }

    public string? ReadBy { get; set; }

    public DateTime? ReadOn { get; set; }

    public int? PageNo { get; set; }
}

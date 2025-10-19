using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class TruckArrivalSheet0001
{
    public int Tasid { get; set; }

    public int? Tasno { get; set; }

    public DateTime? Tasdate { get; set; }

    public int? Manid { get; set; }

    public int? Manno { get; set; }

    public string? Vehicle { get; set; }

    public string? Driver { get; set; }

    public int? Totpackets { get; set; }

    public decimal? Totweight { get; set; }

    public int? Totdockets { get; set; }

    public string? Branchcode { get; set; }

    public string? Fincode { get; set; }

    public DateTime? Tastime { get; set; }

    public int? Thcid { get; set; }

    public int? Thcno { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }
}

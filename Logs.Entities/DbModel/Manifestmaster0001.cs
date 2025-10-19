using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Manifestmaster0001
{
    public int ManId { get; set; }

    public int? ManNo { get; set; }

    public DateTime? Date { get; set; }

    public int? AlsNo { get; set; }

    public string? ToStation { get; set; }

    public decimal? Cft { get; set; }

    public decimal? Weight { get; set; }

    public decimal? TotalPackets { get; set; }

    public string? Vehicle { get; set; }

    public string? DriversName { get; set; }

    public decimal? TotalDockets { get; set; }

    public string? Branchcode { get; set; }

    public string? FinCode { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }

    public int? Alsid { get; set; }

    public bool? Manddtruck { get; set; }

    public bool? Ewbconsolidated { get; set; }

    public string? Cewbno { get; set; }

    public DateTime? CewbDate { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Vehiclerouts0001
{
    public int Vrid { get; set; }

    public int? Thcno { get; set; }

    public int? Thcid { get; set; }

    public string? Station { get; set; }

    public int? Slno { get; set; }

    public bool? Arrived { get; set; }

    public bool? UnLoaded { get; set; }

    public bool? Departured { get; set; }

    public bool? InTransit { get; set; }

    public DateTime? ArrivalDate { get; set; }

    public DateTime? ArrivalTime { get; set; }

    public DateTime? UnloadDate { get; set; }

    public DateTime? UnloadTime { get; set; }

    public DateTime? DepartureDate { get; set; }

    public DateTime? DepartureTime { get; set; }

    public DateTime? ExpArrivalDate { get; set; }
}

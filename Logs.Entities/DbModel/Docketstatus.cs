using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Docketstatus
{
    public int Dsid { get; set; }

    public int? DsdocketId { get; set; }

    public string? DsdocType { get; set; }

    public int? DsdocId { get; set; }

    public int? Dsdocno { get; set; }

    public DateTime? DsdocDate { get; set; }

    public string? DsdocTime { get; set; }

    public string? Dsactstatus { get; set; }

    public string? Dsstatus { get; set; }

    public string? Dsuser { get; set; }

    public DateTime? Entrydate { get; set; }

    public string? Fincode { get; set; }

    public string? Branchcode { get; set; }

    public string? Remarks { get; set; }
}

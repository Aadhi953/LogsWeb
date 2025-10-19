using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Finyear2023
{
    public int Finid { get; set; }

    public string? Companycode { get; set; }

    public string? Branchcode { get; set; }

    public DateTime? Opdate { get; set; }

    public DateTime? Clddate { get; set; }

    public string? Fincode { get; set; }

    public string? Fincaption { get; set; }

    public string? Path { get; set; }

    public string? Secondpath { get; set; }

    public string? Autobackuppath { get; set; }

    public string? Cofincode { get; set; }

    public bool? Islocked { get; set; }
}

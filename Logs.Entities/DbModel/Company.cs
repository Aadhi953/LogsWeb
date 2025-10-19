using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Company
{
    public DateTime? Clddate { get; set; }

    public string? Addr1 { get; set; }

    public string? Addr2 { get; set; }

    public string? Addr3 { get; set; }

    public string? Addr4 { get; set; }

    public string Code { get; set; } = null!;

    public string? Name { get; set; }

    public string? Dispname { get; set; }

    public string? Cstno { get; set; }

    public string? Tin { get; set; }

    public string? Cformat { get; set; }

    public string? Csymbol { get; set; }

    public string? Email { get; set; }

    public string? Jurid { get; set; }

    public string? Kgst { get; set; }

    public DateTime? Opdate { get; set; }

    public string? Panno { get; set; }

    public string? Phone1 { get; set; }

    public string? Phone2 { get; set; }

    public string? Path { get; set; }

    public string? SecondPath { get; set; }

    public string? Autobackuppath { get; set; }

    public string Acctype { get; set; } = null!;

    public string? Gstin { get; set; }

    public string? Stno { get; set; }

    public string? Website { get; set; }
}

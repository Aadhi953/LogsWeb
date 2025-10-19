using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Employeemaster
{
    public long? Transid { get; set; }

    public string Empid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Relation { get; set; }

    public string? Parentname { get; set; }

    public string? Address1 { get; set; }

    public string? Address2 { get; set; }

    public string? Address3 { get; set; }

    public string? Address4 { get; set; }

    public string? Address5 { get; set; }

    public double? Expsal { get; set; }

    public string? Firm1 { get; set; }

    public string? Firm2 { get; set; }

    public string? Firm3 { get; set; }

    public double? Sal1 { get; set; }

    public double? Sal2 { get; set; }

    public double? Sal3 { get; set; }

    public string? Phone { get; set; }

    public string? Mobile { get; set; }

    public string? Email { get; set; }

    public string? Gender { get; set; }

    public string? Marital { get; set; }

    public string? Bloodgroup { get; set; }

    public DateTime? Dob { get; set; }

    public string? Branch { get; set; }

    public string? Grade { get; set; }

    public string? Designation { get; set; }

    public string? ApType { get; set; }

    public double? Salary { get; set; }

    public decimal? Insentieve { get; set; }

    public byte[]? Photo { get; set; }

    public byte[]? File { get; set; }

    public string? Name1 { get; set; }

    public string? Relation1 { get; set; }

    public string? Phone1 { get; set; }

    public string? Email1 { get; set; }

    public string? Name2 { get; set; }

    public string? Relation2 { get; set; }

    public string? Phone2 { get; set; }

    public string? Email2 { get; set; }

    public string? Passno { get; set; }

    public DateTime? Dateofissue { get; set; }

    public DateTime? Dateofexpiry { get; set; }

    public string? Userid { get; set; }

    public DateTime Date1 { get; set; }

    public string Spouse { get; set; } = null!;

    public DateTime? Dateofjoin { get; set; }

    public string Pano { get; set; } = null!;

    public string Dlno { get; set; } = null!;

    public string? Fathername { get; set; }

    public string? Mothername { get; set; }

    public string? District { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public string? Mothertounge { get; set; }

    public string? Reglion { get; set; }

    public string? Qc1 { get; set; }

    public string? Qc2 { get; set; }

    public string? Qc3 { get; set; }

    public string? Qu1 { get; set; }

    public string? Qu2 { get; set; }

    public string? Qu3 { get; set; }

    public DateTime? Qf1 { get; set; }

    public DateTime? Qf2 { get; set; }

    public DateTime? Qf3 { get; set; }

    public DateTime? Qt1 { get; set; }

    public DateTime? Qt2 { get; set; }

    public DateTime? Qt3 { get; set; }

    public string? Qdet1 { get; set; }

    public string? Qdet2 { get; set; }

    public string? Qdet3 { get; set; }

    public string? Ed1 { get; set; }

    public string? Ed2 { get; set; }

    public string? Ed3 { get; set; }

    public string? Edet1 { get; set; }

    public string? Edet2 { get; set; }

    public string? Edet3 { get; set; }

    public int? Eyear1 { get; set; }

    public int? Eyear2 { get; set; }

    public int? Eyear3 { get; set; }

    public int? Emonth1 { get; set; }

    public int? Emonth2 { get; set; }

    public int? Emonth3 { get; set; }

    public DateTime? Empcancel { get; set; }

    public string? Empusridprefix { get; set; }
}

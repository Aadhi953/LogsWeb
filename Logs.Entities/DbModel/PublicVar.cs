using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class PublicVar
{
    public string? VarType { get; set; }

    public string? VarName { get; set; }

    public string? VarValues { get; set; }

    public string? VarDescription { get; set; }

    public string? Pass { get; set; }

    public string? MachineName { get; set; }

    public string? VarApplicable { get; set; }

    public string? VarApplicableId { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class SettingsMachine
{
    public string? VarType { get; set; }

    public string? VarName { get; set; }

    public string? VarValues { get; set; }

    public string? VarDescription { get; set; }
}

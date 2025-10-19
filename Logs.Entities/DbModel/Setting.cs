using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Setting
{
    public int SettingsId { get; set; }

    public string? SettingsType { get; set; }

    public string? SettingsCode { get; set; }

    public string? SettingsName { get; set; }

    public string? SettingsValue { get; set; }

    public string? SettingsDescription { get; set; }

    public string? SettingsApplicable { get; set; }

    public string? SettingsApplicableId { get; set; }
}

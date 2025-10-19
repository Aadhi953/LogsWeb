using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Version
{
    public int? VersionId { get; set; }

    public string? VersionNo { get; set; }

    public DateTime? VersionDate { get; set; }

    public string? VersionFix { get; set; }

    public bool? IsMandatory { get; set; }
}

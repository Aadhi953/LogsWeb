using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class UploadFiles0001
{
    public int FileId { get; set; }

    public string FormId { get; set; } = null!;

    public int? Refid { get; set; }

    public string? FileType { get; set; }

    public string? DocType { get; set; }

    public string? Description { get; set; }

    public string? FilePath { get; set; }

    public string? FileName { get; set; }

    public string? ActPath { get; set; }
}

using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class DocumentAttachment
{
    public int? DaId { get; set; }

    public string? FormName { get; set; }

    public int? FormId { get; set; }

    public string? BranchCode { get; set; }

    public string? FileType { get; set; }

    public string? DocType { get; set; }

    public string? DocNo { get; set; }

    public string? DocDescription { get; set; }

    public DateTime? DocValidUpto { get; set; }

    public string? FilePath { get; set; }

    public string? FileName { get; set; }

    public string? FileFtp { get; set; }

    public string? UploadUserId { get; set; }

    public DateTime? UpLoadDate { get; set; }
}

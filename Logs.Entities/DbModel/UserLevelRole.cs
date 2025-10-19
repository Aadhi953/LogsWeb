using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class UserLevelRole
{
    public int UlrId { get; set; }

    public int? UlrUlid { get; set; }

    public int? UlrDocId { get; set; }

    public bool? UlrAdd { get; set; }

    public bool? UlrView { get; set; }

    public bool? UlrList { get; set; }

    public bool? UlrEdit { get; set; }

    public bool? UlrCancel { get; set; }

    public bool? UlrPrint { get; set; }

    public bool? UlrApproval { get; set; }

    public bool? UlrAllowBackEntry { get; set; }

    public bool? UlrAllowFutureEntry { get; set; }

    public int? UlrBackEntryDays { get; set; }

    public int? UlrFutureEntryDays { get; set; }

    public int? UlrEditHours { get; set; }

    public int? UlrCancelHours { get; set; }
}

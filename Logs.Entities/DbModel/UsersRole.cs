using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class UsersRole
{
    public int UrId { get; set; }

    public int UrUserKey { get; set; }

    public int? UrDocId { get; set; }

    public bool? UrAdd { get; set; }

    public bool? UrView { get; set; }

    public bool? UrList { get; set; }

    public bool? UrEdit { get; set; }

    public bool? UrCancel { get; set; }

    public bool? UrPrint { get; set; }

    public bool? UrApproval { get; set; }

    public bool? UrAllowBackEntry { get; set; }

    public bool? UrAllowFutureEntry { get; set; }

    public int? UrBackEntryDays { get; set; }

    public int? UrFutureEntryDays { get; set; }

    public int? UrEditHours { get; set; }

    public int? UrCancelHours { get; set; }
}

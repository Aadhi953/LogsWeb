using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class User
{
    public int UserKey { get; set; }

    public int? UserUlid { get; set; }

    public string? UserName { get; set; }

    public string? UserId { get; set; }

    public string? UserPassword { get; set; }

    public bool? UserActive { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? SessionId { get; set; }
}

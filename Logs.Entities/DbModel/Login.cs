using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class Login
{
    public int? UserLevel { get; set; }

    public string? UserName { get; set; }

    public string? Userid { get; set; }

    public string? Password { get; set; }

    public string? Modules { get; set; }
}

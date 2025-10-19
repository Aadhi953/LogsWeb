using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class RememberMe
{
    public string? Narration { get; set; }

    public DateTime? Date { get; set; }

    public DateTime? Duedate { get; set; }

    public decimal? Showbefore { get; set; }

    public string? Userid { get; set; }

    public long Recno { get; set; }
}

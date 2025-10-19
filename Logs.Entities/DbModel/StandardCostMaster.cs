using System;
using System.Collections.Generic;

namespace Logs.Entities.DbModel;

public partial class StandardCostMaster
{
    public int ScmId { get; set; }

    public string ScmDocNo { get; set; } = null!;

    public DateOnly ScmDocDate { get; set; }

    public DateOnly ScmFromDate { get; set; }

    public DateOnly ScmToDate { get; set; }

    public string? EntryUser { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? ModiUser { get; set; }

    public DateTime? ModiDate { get; set; }

    public virtual ICollection<StandardCostDetail> StandardCostDetails { get; set; } = new List<StandardCostDetail>();
}

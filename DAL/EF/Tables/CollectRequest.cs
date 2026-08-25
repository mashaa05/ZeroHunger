using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class CollectRequest
{
    public int CId { get; set; }

    public int RestId { get; set; }

    public int? EmpId { get; set; }

    public DateTime Time { get; set; }

    public int OrderStatus { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? CollectedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual ICollection<CollectionDetail> CollectionDetails { get; set; } = new List<CollectionDetail>();

    public virtual Employee? Emp { get; set; }

    public virtual Restaurant Rest { get; set; } = null!;
}

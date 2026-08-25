using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class Restaurant
{
    public int RestId { get; set; }

    public string RestName { get; set; } = null!;

    public string RestAddress { get; set; } = null!;

    public string RestPhn { get; set; } = null!;

    public virtual ICollection<CollectRequest> CollectRequests { get; set; } = new List<CollectRequest>();
}

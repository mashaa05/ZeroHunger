using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class CollectionDetail
{
    public int Id { get; set; }

    public int CId { get; set; }

    public int Quantity { get; set; }

    public string FoodName { get; set; } = null!;

    public virtual CollectRequest CIdNavigation { get; set; } = null!;
}

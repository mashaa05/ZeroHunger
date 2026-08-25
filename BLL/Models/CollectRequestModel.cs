using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Models
{
    public class CollectRequestModel
    {
        public int CId { get; set; }

        public int RestId { get; set; }

        public int? EmpId { get; set; }

        public DateTime Time { get; set; }

        public int OrderStatus { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? CollectedAt { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}

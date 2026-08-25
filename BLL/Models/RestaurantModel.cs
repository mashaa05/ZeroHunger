using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Models
{
    public class RestaurantModel
    {
        public int RestId { get; set; }

        public string RestName { get; set; } = null!;

        public string RestAddress { get; set; } = null!;

        public string RestPhn { get; set; } = null!;
    }
}

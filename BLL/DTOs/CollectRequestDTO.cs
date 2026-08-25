using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BLL.DTOs
{
    public class CollectRequestDTO
    {
        [Required(ErrorMessage = "Restaurant ID is required.")]
        public int RestaurantId { get; set; }

        [Required(ErrorMessage = "Preservation time is required.")]
        public DateTime MaxPreservationTime { get; set; }

        [Required(ErrorMessage = "Order status is required.")]
        public int OrderStatus { get; set; }
    }
}

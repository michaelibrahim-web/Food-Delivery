using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.Entities
{
    public class Order: BaseEntity
    {
        
        public int UserId { get; set; }
        public int FoodId { get; set; }
        public int RestaurantId { get; set; }
       

        // Navigation properties
        public User User { get; set; }
        public Food Food { get; set; }
        public Restaurant Restaurant { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.Entities
{
    public class Courier:BaseEntity
    {
      
       public int  RestaurantId { get; set; }   
        public string Location { get; set; }= string.Empty;


        // Navigation property
        public Restaurant Restaurant { get; set; }
    }
}

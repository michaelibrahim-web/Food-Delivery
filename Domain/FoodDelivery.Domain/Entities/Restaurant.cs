using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Domain.Entities
{
    public class Restaurant: BaseEntity
    {
       
        public string Name { get; set; } = string.Empty;
        public string Location{ get;set; }= string.Empty;
        // Navigation property
        public Courier Courier { get; set; }
        public ICollection<Order> Orders { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Contract.Response
{
    public class FoodResponse
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        

        public decimal Price { get; set; }

    
    }
}

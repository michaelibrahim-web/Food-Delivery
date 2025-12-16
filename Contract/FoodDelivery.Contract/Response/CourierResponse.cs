using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Contract.Response
{
    public class CourierResponse
    {
        public int Id { get; set; }
        public string Location { get; set; } = string.Empty;
    }
}

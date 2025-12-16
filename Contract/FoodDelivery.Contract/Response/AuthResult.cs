using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Contract.Response
{
    public class AuthResult(string token, DateTime expiration)
    {
       
       public string Token { get; set; } = token;
     public DateTime Expiration { get; set; } = expiration;
    }
}

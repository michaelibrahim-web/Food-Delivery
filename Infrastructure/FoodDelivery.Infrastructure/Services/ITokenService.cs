using FoodDelivery.Contract.Request;
using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Infrastructure.Services
{
    public interface ITokenService
    {
        AuthResult CreateToken(User user);
    }
}

using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using FoodDelivery.Domain.Entities;

namespace FoodeDelivery.Application.Restuarants.Command.Register
{
    public class CreateRestaurantHnadler : IRequestHandler<CreateRestuarantCommand, RestaurantResponse>
    {
        private IRestuarantRepository _restuarantRepository;
        public CreateRestaurantHnadler(IRestuarantRepository restuarantRepository)
        {
            _restuarantRepository = restuarantRepository;
        }
        public async Task<RestaurantResponse> Handle(CreateRestuarantCommand request, CancellationToken cancellationToken)
        {
            var result = new Restaurant
            {
                Name = request.Name,
                Location = request.Address
            };
             await _restuarantRepository.AddRestaurantAsync(result);

            var response = new RestaurantResponse
            {Id = result.Id,
                Name = result.Name,
                Location = result.Location
            };
            return response;
        }
    }
}

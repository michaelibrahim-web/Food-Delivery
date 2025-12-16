using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Restuarants.Command.Update
{
    public class UpdateRestuarantHandler : IRequestHandler<UpdateRestuarantCommand, RestaurantResponse>
    {
        private readonly IRestuarantRepository _restuarantRepository;
        public UpdateRestuarantHandler(IRestuarantRepository restuarantRepository)
        {
            _restuarantRepository = restuarantRepository;

        }
        public async Task<RestaurantResponse> Handle(UpdateRestuarantCommand request, CancellationToken cancellationToken)
        {
            var restuarant = await _restuarantRepository.GetRestaurantByIdAsync(request.Id);
            if (restuarant == null)
            {
                throw new Exception("Restuarant not found");
            }
            restuarant.Name = request.Name;
            restuarant.Location = request.Address;
           await _restuarantRepository.UpdateRestaurantAsync(restuarant);
            var response = new RestaurantResponse
            {
                Name = restuarant.Name,
                Location = restuarant.Location
            };
            return response;


        }
    }
}

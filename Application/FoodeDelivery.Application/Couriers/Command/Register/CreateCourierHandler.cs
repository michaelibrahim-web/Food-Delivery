using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interface.Repository;
using FoodDelivery.Infrastructure;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Couriers.Command.Register
{
    public class CreateCourierHandler : IRequestHandler<CreateCourierCommand, CourierResponse>
    {
        private readonly ICourierRepository _courierRepository;
        private readonly IRestuarantRepository _restuarantRepository;
        public CreateCourierHandler(ICourierRepository courierRepository,IRestuarantRepository restuarant)
        {
            _courierRepository = courierRepository;
            _restuarantRepository = restuarant;
        }   
        public async Task<CourierResponse> Handle(CreateCourierCommand request, CancellationToken cancellationToken)
        {
            var restuaramt = await _restuarantRepository.GetRestaurantByIdAsync(request.RestaurantId);
            if(restuaramt == null)
            {
                throw new Exception("Restaurant not found");
            }
            var result = new Courier
            {
                RestaurantId = request.RestaurantId,
                Location = request.Location
            };
            var courier = _courierRepository.AddCourierAsync(result);
            var response = new CourierResponse
            {Id = result.Id,
                Location = result.Location
            };  
            return response;
        }
    }
}

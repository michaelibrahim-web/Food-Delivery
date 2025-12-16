using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Restuarants.Query.GetAll
{
    public class GetAllRestaurantHandler : IRequestHandler<GetAllRetuarantQuery, IEnumerable<RestaurantResponse>>
    {
        private readonly IRestuarantRepository _restaurantRepository;
        public GetAllRestaurantHandler(IRestuarantRepository restuarantRepository)
        {
            _restaurantRepository = restuarantRepository;

        }
        public async Task<IEnumerable<RestaurantResponse>> Handle(GetAllRetuarantQuery request, CancellationToken cancellationToken)
        {
          var restuarants=await _restaurantRepository.GetAllRestaurantsAsync();
            IList<RestaurantResponse> response =new List<RestaurantResponse>();
            foreach (var restuarant in restuarants)
            {
                response.Add(new RestaurantResponse
                {
                    Id = restuarant.Id,
                    Name = restuarant.Name,
                    Location = restuarant.Location
                });

            }
            return response;


        }
    }
}

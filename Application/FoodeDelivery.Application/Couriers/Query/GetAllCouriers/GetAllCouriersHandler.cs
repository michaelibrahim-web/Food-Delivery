using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Couriers.Query.GetAllCouriers
{
 
    public class GetAllCouriersHandler : IRequestHandler<GetAllCouriersQuery, IEnumerable<CourierResponse>>
    {
        private readonly ICourierRepository _courierRepository;
        public GetAllCouriersHandler(ICourierRepository courierRepository)
        {
            _courierRepository = courierRepository;

        }
        public async Task<IEnumerable<CourierResponse>> Handle(GetAllCouriersQuery request, CancellationToken cancellationToken)
        {
           var couriers =await  _courierRepository.GetAllCouriersAsync();
            IList<CourierResponse> response = new List<CourierResponse>();
            foreach (var courier in couriers)
            {
                response.Add( new CourierResponse
                {
                   Id = courier.Id,
                   

                    Location = courier.Location,
                    
                });
            }
            return response;
        }
    }
}

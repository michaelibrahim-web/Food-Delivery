using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Orders.Query.GetOrderByUserId
{
    public class GetOrderByUserIdHandler : IRequestHandler<GetOrderByUserIdQuery, IEnumerable<OrderResponse>>
    {
        private readonly IOrderRepository _orderRepository;
        public GetOrderByUserIdHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;

        }
        public async Task<IEnumerable<OrderResponse>> Handle(GetOrderByUserIdQuery request, CancellationToken cancellationToken)
        {
           var orders = await _orderRepository.GetOrdersByUserIdAsync(request.UserId);
            IList<OrderResponse> response =new List<OrderResponse>();
            foreach (var order in orders) { 
                response.Add(new OrderResponse
                {Id = order.Id,
                    UserId = order.UserId,
                    FoodId = order.FoodId,
                    RestuarantId = order.RestaurantId
                }); 
            }
            return response;   
        }
    }
}

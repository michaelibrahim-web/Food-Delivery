using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Orders.Qoery.GetAllOrder
{
    public class GetAllOrderHandler : IRequestHandler<GetAllOrdersQuery, IEnumerable<OrderResponse>>
    {
        private readonly IOrderRepository _orderRepository;
        public GetAllOrderHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;

        }
        public async Task<IEnumerable<OrderResponse>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
        {
            var orders = _orderRepository.GetAllOrdersAsync();
            IList<OrderResponse> orderResponse = new List<OrderResponse>();
            foreach (var order in orders.Result)
            {
                orderResponse.Add(new OrderResponse
                {Id = order.Id,
                    UserId = order.UserId,
                    FoodId = order.FoodId,
                    RestuarantId = order.RestaurantId
                });
            }

            return orderResponse;
        }
    }
}

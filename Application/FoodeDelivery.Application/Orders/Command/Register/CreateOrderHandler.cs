using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using FoodDelivery.Domain.Entities;
namespace FoodeDelivery.Application.Orders.Command.Register
{
    internal class CreateOrderHandler : IRequestHandler<CreateOrderCommand, OrderResponse>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUserRepository _userRepository;
        private readonly IFoodRepository _foodRepository;
        private readonly IRestuarantRepository _restuarantRepository;
        public CreateOrderHandler(IOrderRepository orderRepository, IUserRepository userRepository, IFoodRepository foodRepository, IRestuarantRepository restuarantRepository)
        {
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _foodRepository = foodRepository;
            _restuarantRepository = restuarantRepository;
        }
        public async Task<OrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByIdAsync(request.UserId);
            if (user==null)
            {
                throw new Exception("User not found");
            }
            var food=await _foodRepository.GetFoodByIdAsync(request.FoodId);
            if (food==null)
            {
                throw new Exception("Food not found");
            }
            var restuarant = await _restuarantRepository.GetRestaurantByIdAsync(request.RestaurantId); 
            if (restuarant==null)
            {
               throw new Exception("Restuarant not found");
            }
            var order = new Order
            {
                UserId = request.UserId,
                FoodId = request.FoodId,
                RestuarantId = request.RestaurantId,
             };

            await _orderRepository.AddOrderAsync(order);
            var response = new OrderResponse
            {
                Id = order.Id,
                UserId = order.UserId,
                FoodId = order.FoodId,
                RestuarantId = order.RestuarantId,
            };
         
            user.Orders = (ICollection<Order>)order;
            return response;

        }
    }
}

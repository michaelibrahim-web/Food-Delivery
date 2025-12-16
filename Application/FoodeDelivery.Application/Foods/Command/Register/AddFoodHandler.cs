using FoodDelivery.Contract.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Domain.Interface.Repository;
using FoodDelivery.Domain.Entities;

namespace FoodeDelivery.Application.Foods.Command.Register
{
    public class AddFoodHandler : IRequestHandler<AddFoodCommand, FoodResponse>
    {
        private readonly IFoodRepository _foodRepository;   
        public AddFoodHandler(IFoodRepository foodRepository)
        {
            _foodRepository = foodRepository;
        }

        public async Task<FoodResponse> Handle(AddFoodCommand request, CancellationToken cancellationToken)
        {
            var food =new Food
            {
                Name = request.name,
                Price = request.Price
            };
          await  _foodRepository.AddFoodAsync(food);
            var response = new FoodResponse
            {
                Name = food.Name,
                Price = food.Price
            };
            return response;
        }
    }
}

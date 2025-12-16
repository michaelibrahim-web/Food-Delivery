using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Foods.Command.Update
{
    public class UpdateFoodHandler : IRequestHandler<UpdateFoodCommand, FoodResponse>
    {
        private readonly IFoodRepository _foodRepository;
        public UpdateFoodHandler(IFoodRepository foodRepository)
        {
            _foodRepository = foodRepository;

        }
        public async Task<FoodResponse> Handle(UpdateFoodCommand request, CancellationToken cancellationToken)
        {
            var food = await _foodRepository.GetFoodByIdAsync(request.Id);
            if (food == null)
            {
                throw new Exception("Food not found");
            }
            food.Name = request.Name;
            food.Price = request.Price;
           await _foodRepository.UpdateFoodAsync(food);
            var response = new FoodResponse { 
              Name = food.Name,
              Price = food.Price
            };
            return response;
        }
    }
}

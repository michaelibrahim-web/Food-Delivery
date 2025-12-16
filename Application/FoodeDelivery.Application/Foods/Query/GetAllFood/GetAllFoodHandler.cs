using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Foods.Query.GetAllFood
{
    internal class GetAllFoodHandler : IRequestHandler<GetAllFoodCommand, IEnumerable<FoodResponse>>
    {
        private readonly IFoodRepository _foodRepository;
        public GetAllFoodHandler(IFoodRepository foodRepository)
        {
            _foodRepository = foodRepository;

        }
        public async Task<IEnumerable<FoodResponse>> Handle(GetAllFoodCommand request, CancellationToken cancellationToken)
        {
           var foods = await _foodRepository.GetAllFoodsAsync();
            IList<FoodResponse> response = new List<FoodResponse>();
            foreach(var food in foods)
            {
                response.Add( new FoodResponse
                {
                    Id = food.Id,
                    Name = food.Name,
          
                    Price = food.Price
                });
            }

            return response;
        }
    }
}

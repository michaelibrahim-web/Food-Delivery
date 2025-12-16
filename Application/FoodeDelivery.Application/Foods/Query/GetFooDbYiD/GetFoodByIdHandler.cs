using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;

namespace FoodeDelivery.Application.Foods.Query.GetFooDbYiD
{
    internal class GetFoodByIdHandler : IRequestHandler<GetFoodByIdQuery, FoodResponse>
    {
        private readonly IFoodRepository _repo;
        public GetFoodByIdHandler(IFoodRepository repo)
        {
            _repo = repo;
        }
        public async Task<FoodResponse> Handle(GetFoodByIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _repo.GetFoodByIdAsync(request.Id);
            var food = new FoodResponse
            {
                Id = result.Id,
                Name = result.Name,
              
                Price = result.Price
            };
            return food;
        }
    }
}

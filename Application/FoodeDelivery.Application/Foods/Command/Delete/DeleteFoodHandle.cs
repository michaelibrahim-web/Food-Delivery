using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Foods.Command.Delete
{
    public class DeleteFoodHandle : IRequestHandler<DeleteFoodCommand, bool>
    {
        private readonly IFoodRepository _foodRepository;
        public DeleteFoodHandle(IFoodRepository foodRepository)
        {
            _foodRepository = foodRepository;

        }
        public async Task<bool> Handle(DeleteFoodCommand request, CancellationToken cancellationToken)
        {
           var food = await _foodRepository.GetFoodByIdAsync(request.Id);
              if (food == null)
                return false;
              await _foodRepository.DeleteFoodAsync(food.Id);
            return true;
        }
    }
}

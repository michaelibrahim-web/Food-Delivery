using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Domain.Entities;
namespace FoodDelivery.Domain.Interface.Repository
{
    public interface IFoodRepository
    {
        Task<IEnumerable<Food>> GetAllFoodsAsync();
        Task<Food> GetFoodByIdAsync(int id);
        Task AddFoodAsync(Food food);
        Task UpdateFoodAsync(Food food);
        Task DeleteFoodAsync(int id);
    }
}

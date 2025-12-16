using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Domain.Interface.Repository
{
    public interface ICourierRepository
    {
        Task<IEnumerable<Courier>> GetAllCouriersAsync();
        Task<Courier> GetCourierByIdAsync(int id);
        Task AddCourierAsync(Courier courier);
        Task UpdateCourierAsync(Courier courier);
        Task DeleteCourierAsync(int id);
    }
}

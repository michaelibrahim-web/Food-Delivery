using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interface.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDelivery.Infrastructure.Repository
{
    public class CourierRepository : ICourierRepository
    {
        private readonly FoodDeliveryDbContext _context;

        public CourierRepository(FoodDeliveryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Courier>> GetAllCouriersAsync()
        {
            return await _context.Couriers.ToListAsync();
        }

        public async Task<Courier> GetCourierByIdAsync(int id)
        {
            return await _context.Couriers.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddCourierAsync(Courier courier)
        {
            await _context.Couriers.AddAsync(courier);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCourierAsync(Courier courier)
        {
            _context.Couriers.Update(courier);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCourierAsync(int id)
        {
            var courier = await _context.Couriers.FindAsync(id);
            if (courier != null)
            {
                _context.Couriers.Remove(courier);
                await _context.SaveChangesAsync();
            }
        }
    }
}

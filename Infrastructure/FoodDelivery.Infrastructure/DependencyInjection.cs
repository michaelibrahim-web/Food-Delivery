using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodDelivery.Infrastructure.Repository;
using FoodDelivery.Domain.Interface.Repository;

namespace FoodDelivery.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, ConfigurationManager config)
        {
            services.AddDbContext<FoodDeliveryDbContext>(options =>
                    options.UseSqlServer(config.GetConnectionString("DefaultConnection"))
                    
                );
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IFoodRepository, FoodRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IRestuarantRepository, RestaurantRepository>();
            services.AddScoped<ICourierRepository, CourierRepository>();

            return services;
        }   
    }
}

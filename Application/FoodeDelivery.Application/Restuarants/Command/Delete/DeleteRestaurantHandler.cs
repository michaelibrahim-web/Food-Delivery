using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Restuarants.Command.Delete
{
    public class DeleteRestaurantHandler : IRequestHandler<DeleteRestaurantCommand, bool>
    {
        private readonly IRestuarantRepository _restuarantRepository;
        public DeleteRestaurantHandler(IRestuarantRepository restuarantRepository)
        {
            _restuarantRepository = restuarantRepository;

        }
        public async Task<bool> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
        {
            var restuarant= await _restuarantRepository.GetRestaurantByIdAsync(request.Id);
            if(restuarant == null)
            {
                return false;
            }
            await  _restuarantRepository.DeleteRestaurantAsync(request.Id);
           
            return true;
        }
    }
}

using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Users.Commands.Delete
{
    public class DeleteUserHandle : IRequestHandler<DeleteUserCommand, bool>
    {
     private readonly IUserRepository _userRepository;
        public DeleteUserHandle(IUserRepository userRepository)
        {
            _userRepository = userRepository;

        }
        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByIdAsync(request.Id);
            if (user == null)
            {
                return false;
            }
            await _userRepository.DeleteUserAsync(request.Id);
            return true;

        }
    }
}

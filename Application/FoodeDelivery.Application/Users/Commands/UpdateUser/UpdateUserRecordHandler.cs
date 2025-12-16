using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Users.Commands.UpdateUser
{
    public class UpdateUserRecordHandler : IRequestHandler<UpdateUserRecorderCommand, UserResponse>
    {
        private readonly IUserRepository _userRepository;
        public UpdateUserRecordHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
            
        }
        public async Task<UserResponse> Handle(UpdateUserRecorderCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByIdAsync(request.Id);
            if (user == null) throw new ArgumentNullException(nameof(user));

            user.Username = request.Username;
            user.Email = request.Email;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Role = request.Role;
            user.Location = request.Location;

            await _userRepository.UpdateUserAsync(user);

            return new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role,
                Location = user.Location
            };
        }
    }
}

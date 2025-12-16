using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Users.Query.Get
{
    public class GetUsersHandler : IRequestHandler<GetUsersQuery, IEnumerable<UserResponse>>
    {
        private readonly IUserRepository _userRepository;
        public GetUsersHandler(IUserRepository repository)
        {
            _userRepository = repository;
            
        }
        public async Task<IEnumerable<UserResponse>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
           var users= await _userRepository.GetAllUsersAsync();
            var userResponses = new List<UserResponse>();
            foreach (var user in users) { 
                userResponses.Add(new UserResponse(
                 Id: user.Id,
                   Username: user.Username,
                    Email: user.Email,
                    FirstName: user.FirstName,
                    LastName: user.LastName,
                    Role: user.Role,
                    Location: user.Location
                    ));

            }
            return userResponses;  

        }
    }
}

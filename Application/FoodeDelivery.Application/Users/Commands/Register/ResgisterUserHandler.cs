using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using FoodDelivery.Infrastructure.Services;
using FoodDelivery.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodeDelivery.Application.Users.Commands.Register
{
    public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, AuthResult>
    {
        private readonly IUserRepository _repo;
        private readonly ITokenService _tokenService;

        public RegisterUserHandler(IUserRepository repo, ITokenService tokenService)
        {
            _repo = repo;
            _tokenService = tokenService;
        }

        public async Task<AuthResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
          
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            await _repo.AddUserAsync(user);

            // return JWT
            return _tokenService.CreateToken(user);
        }
    }
    }

using FoodDelivery.Contract.Response;
using FoodDelivery.Domain.Interface.Repository;
using FoodDelivery.Infrastructure.Services;
using MediatR;

public class LoginQueryHandler : IRequestHandler<LoginUserQueryCommand, AuthResult>
{
    private readonly IUserRepository _repo;
    private readonly ITokenService _tokenService;

    public LoginQueryHandler(IUserRepository repo, ITokenService tokenService)
    {
        _repo = repo;
        _tokenService = tokenService;
    }

    public async Task<AuthResult> Handle(LoginUserQueryCommand request, CancellationToken cancellationToken)
    {
        var user = await _repo.GetUserByUserNameAsync(request.Username)
                   ?? throw new InvalidOperationException("Invalid credentials.");

        var isValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!isValid) throw new InvalidOperationException("Invalid credentials.");

        return _tokenService.CreateToken(user);
    }
}

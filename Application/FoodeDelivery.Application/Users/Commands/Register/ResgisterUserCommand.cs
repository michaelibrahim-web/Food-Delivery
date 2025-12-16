using FoodDelivery.Contract.Response;
using MediatR;
public record RegisterUserCommand(string Username, string Email, string Password) : IRequest<AuthResult>;

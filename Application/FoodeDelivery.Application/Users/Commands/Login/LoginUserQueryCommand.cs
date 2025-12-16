using FoodDelivery.Contract.Response;
using MediatR;
public record LoginUserQueryCommand( string Username, string Password) : IRequest<AuthResult>;

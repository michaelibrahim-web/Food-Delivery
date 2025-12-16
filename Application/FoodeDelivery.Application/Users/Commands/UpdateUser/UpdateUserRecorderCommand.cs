using MediatR;
using FoodDelivery.Contract.Response;
public record UpdateUserRecorderCommand(
    int Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    string Location
) : IRequest<UserResponse>;
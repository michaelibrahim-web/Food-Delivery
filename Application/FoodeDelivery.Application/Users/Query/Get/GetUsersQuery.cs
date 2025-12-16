using FoodDelivery.Contract.Response;
using MediatR;
public record GetUsersQuery(
 
) : IRequest<IEnumerable<UserResponse>>;
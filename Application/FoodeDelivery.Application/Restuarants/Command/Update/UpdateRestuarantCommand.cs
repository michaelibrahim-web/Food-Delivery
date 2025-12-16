using MediatR;
using FoodDelivery.Contract.Response;
public record UpdateRestuarantCommand(
    int Id,
    string Name,
    string Address
) : IRequest<RestaurantResponse>;
using MediatR;
using FoodDelivery.Contract.Response;
public record CreateRestuarantCommand(
    string Name,
    string Address
) : IRequest<RestaurantResponse>;
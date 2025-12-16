using MediatR;
using FoodDelivery.Contract.Response;
public record DeleteRestaurantCommand(
    int Id
) : IRequest<bool>;
using MediatR;
using FoodDelivery.Contract.Response;
public record CreateOrderCommand(
    int UserId,
    int FoodId,
    int RestaurantId
) : IRequest<OrderResponse>;

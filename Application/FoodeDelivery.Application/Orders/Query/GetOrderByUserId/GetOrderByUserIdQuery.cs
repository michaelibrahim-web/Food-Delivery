using MediatR;
using FoodDelivery.Contract.Response;
public record GetOrderByUserIdQuery(
    int UserId
) : IRequest<IEnumerable<OrderResponse>>;
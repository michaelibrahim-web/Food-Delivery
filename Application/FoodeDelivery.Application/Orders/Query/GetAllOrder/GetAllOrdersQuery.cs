using MediatR;
using FoodDelivery.Contract.Response;
public record GetAllOrdersQuery(
) : IRequest<IEnumerable< OrderResponse>>;
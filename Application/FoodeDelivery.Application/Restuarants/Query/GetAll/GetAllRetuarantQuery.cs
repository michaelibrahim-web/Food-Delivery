using MediatR;
using FoodDelivery.Contract.Response;
public record GetAllRetuarantQuery(
) : IRequest<IEnumerable<RestaurantResponse>>;
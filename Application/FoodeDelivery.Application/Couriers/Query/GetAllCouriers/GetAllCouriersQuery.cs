using MediatR;
using FoodDelivery.Contract.Response;
public record GetAllCouriersQuery(
) : IRequest<IEnumerable<CourierResponse>>; 
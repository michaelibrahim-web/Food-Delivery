using MediatR;
using FoodDelivery.Contract.Response;
public record GetAllFoodCommand(
) : IRequest<IEnumerable<FoodResponse>>;
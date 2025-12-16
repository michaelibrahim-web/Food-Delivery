using FoodDelivery.Contract.Response;
using MediatR;
public record GetFoodByIdQuery(int Id) : IRequest<FoodResponse>; 
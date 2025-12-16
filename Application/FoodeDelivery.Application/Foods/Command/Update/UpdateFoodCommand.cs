using MediatR;
using FoodDelivery.Contract.Response;
public record UpdateFoodCommand(
    int Id,
    string Name,
    decimal Price
   
) : IRequest<FoodResponse>;
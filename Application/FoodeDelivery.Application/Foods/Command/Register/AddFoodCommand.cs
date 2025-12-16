using FoodDelivery.Contract.Response;
using MediatR;

public record AddFoodCommand( string name, decimal Price) : IRequest<FoodResponse>;

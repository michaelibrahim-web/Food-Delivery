using MediatR;
using FoodDelivery.Contract.Response;   
public record DeleteOrderCommand
(
    int OrderId
) : IRequest<bool>;  
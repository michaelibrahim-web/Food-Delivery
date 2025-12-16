using MediatR;
using FoodDelivery.Contract.Response;
public record CreateCourierCommand(
    int RestaurantId,
    string Location
) : IRequest<CourierResponse>;
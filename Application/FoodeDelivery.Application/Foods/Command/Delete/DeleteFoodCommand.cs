using MediatR;
public record DeleteFoodCommand(
    int Id
) : IRequest<bool>;
using MediatR;

public record DeleteUserCommand(int Id) : IRequest<bool>;
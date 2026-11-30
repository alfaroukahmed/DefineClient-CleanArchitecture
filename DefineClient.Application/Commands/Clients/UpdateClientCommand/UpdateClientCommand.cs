using MediatR;

namespace DefineClientClean.Application.Features.Clients.Commands;

public record UpdateClientCommand(
    int ClientId,
    string Name,
    string NationalId
) : IRequest<bool>;
using DefineClientClean.Application.DTOs;
using DefineClientClean.DTOs;
using MediatR;

namespace DefineClientClean.Application.Commands.Clients.CreateClient;

public record CreateClientCommand(
    string Name,
    string NationalId,
    string Email,
    decimal Balance,
    string Password 
) : IRequest<ClientDTO>;
using DefineClientClean.Application.DTOs;
using MediatR;

namespace DefineClientClean.Application.Commands.Auth.Login;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<LoginResponse>;
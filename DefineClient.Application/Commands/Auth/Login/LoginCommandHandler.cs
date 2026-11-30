using BCrypt.Net;
using DefineClientClean.Application.DTOs;
using DefineClientClean.Application.Interfaces;
using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.Repositories;
using MediatR;

namespace DefineClientClean.Application.Commands.Auth.Login;

public class LoginCommandHandler
    : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IClientRepository _clientRepository;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(
        IClientRepository clientRepository,
        IJwtService jwtService)
    {
        _clientRepository = clientRepository;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var client = await _clientRepository
            .EmailExistsAsync(request.Email);

        if (client == null)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var passwordValid = BCrypt.Net.BCrypt.Verify(
            request.Password,   
            client.Password);

        if (!passwordValid)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var accessToken = _jwtService.GenerateAccessToken(
            client.ClientId,
            client.Email,
            client.Role);

        var refreshToken = _jwtService.GenerateRefreshToken();

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
}
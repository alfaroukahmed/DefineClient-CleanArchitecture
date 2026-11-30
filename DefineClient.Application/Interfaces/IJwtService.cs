namespace DefineClientClean.Application.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(
        int clientId,
        string email,
        string role);

    string GenerateRefreshToken();
}
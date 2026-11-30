using DefineClientClean.Application.DTOs;
using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.DTOs;
using DefineClientClean.Entities;
using DefineClientClean.Repositories;
using MediatR;

namespace DefineClientClean.Application.Commands.Clients.CreateClient;

public class CreateClientCommandHandler
    : IRequestHandler<CreateClientCommand, ClientDTO>
{
    private readonly IClientRepository _clientRepository;

    public CreateClientCommandHandler(
        IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public async Task<ClientDTO> Handle(
        CreateClientCommand request,
        CancellationToken cancellationToken)
    {
        // Check Email
        var existingClient =
            await _clientRepository.EmailExistsAsync(request.Email);

        if (existingClient != null)
        {
            throw new InvalidOperationException(
                "Email already exists.");
        }

        // Check National ID
        var existingNationalId =
            await _clientRepository.NationalIdExistsAsync(
                request.NationalId);

        if (existingNationalId != null)
        {
            throw new InvalidOperationException(
                "National ID already exists.");
        }

        // Determine Risk
        int riskId;

        if (request.Balance < 10000)
        {
            riskId = 1;
        }
        else if (request.Balance < 50000)
        {
            riskId = 2;
        }
        else
        {
            riskId = 3;
        }

        // Create Client
        var client = new Client
        {
            Name = request.Name,
            NationalId = request.NationalId,
            Email = request.Email,
            Balance = request.Balance,
            Role = "Client",
            RiskId = riskId,
            isactive = true
        };

        // Save
        await _clientRepository.AddAsync(client);

        // Return DTO
        return new ClientDTO
        {
            ClientId = client.ClientId,
            Name = client.Name,
            NationalId = client.NationalId,
            Email = client.Email,
            Balance = client.Balance,
            Role = client.Role,
            RiskId = client.RiskId
        };
    }
}
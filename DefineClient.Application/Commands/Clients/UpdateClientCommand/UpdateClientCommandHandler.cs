using DefineClientClean.Application.Interfaces.Repositories;
using DefineClientClean.Repositories;
using MediatR;

namespace DefineClientClean.Application.Features.Clients.Commands;

public class UpdateClientCommandHandler
    : IRequestHandler<UpdateClientCommand, bool>
{
    private readonly IClientRepository _clientRepository;

    public UpdateClientCommandHandler(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public async Task<bool> Handle(
        UpdateClientCommand request,
        CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByIdAsync(request.ClientId);

        if (client == null)
            return false;

        client.Name = request.Name;
        client.NationalId = request.NationalId;

        await _clientRepository.UpdateAsync(client);

        return true;
    }
}
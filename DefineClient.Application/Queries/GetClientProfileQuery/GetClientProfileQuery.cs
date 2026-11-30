using DefineClientClean.DTOs;
using MediatR;

namespace DefineClientClean.Application.Queries.Clients.GetClientProfile;

public record GetClientProfileQuery(int ClientId) : IRequest<ClientProfileWithOrdersDto?>;
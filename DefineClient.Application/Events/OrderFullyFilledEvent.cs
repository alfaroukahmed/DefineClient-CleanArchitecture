using MediatR;

namespace DefineClientClean.Application.Events;

public record OrderFullyFilledEvent(
    int OrderId
) : INotification;
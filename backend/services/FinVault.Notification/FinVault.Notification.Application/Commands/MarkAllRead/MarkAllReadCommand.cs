using MediatR;

namespace FinVault.Notification.Application.Commands.MarkAllRead;

public record MarkAllReadCommand(Guid UserId) : IRequest<int>;

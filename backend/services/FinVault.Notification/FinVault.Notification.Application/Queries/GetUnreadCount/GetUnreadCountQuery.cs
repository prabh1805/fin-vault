using FinVault.Notification.Application.DTOs;
using MediatR;

namespace FinVault.Notification.Application.Queries.GetUnreadCount;

public record GetUnreadCountQuery(Guid UserId) : IRequest<UnreadCountDto>;

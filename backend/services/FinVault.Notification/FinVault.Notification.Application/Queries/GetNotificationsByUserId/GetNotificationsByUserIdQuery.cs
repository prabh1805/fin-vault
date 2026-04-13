using FinVault.Notification.Application.DTOs;
using MediatR;

namespace FinVault.Notification.Application.Queries.GetNotificationsByUserId;

public record GetNotificationsByUserIdQuery(Guid UserId) : IRequest<List<NotificationDto>>;

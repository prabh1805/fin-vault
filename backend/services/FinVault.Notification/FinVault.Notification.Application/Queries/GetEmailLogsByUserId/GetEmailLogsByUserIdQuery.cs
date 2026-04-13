using FinVault.Notification.Application.DTOs;
using MediatR;

namespace FinVault.Notification.Application.Queries.GetEmailLogsByUserId;

public record GetEmailLogsByUserIdQuery(Guid UserId) : IRequest<List<EmailLogDto>>;

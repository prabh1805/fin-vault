using FinVault.Notification.Application.Commands.MarkAllRead;
using FinVault.Notification.Application.Commands.MarkNotificationRead;
using FinVault.Notification.Application.Queries.GetEmailLogsByUserId;
using FinVault.Notification.Application.Queries.GetNotificationsByUserId;
using FinVault.Notification.Application.Queries.GetUnreadCount;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinVault.Notification.API.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController(IMediator mediator) : ControllerBase
{
    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId)
    {
        var result = await mediator.Send(new GetNotificationsByUserIdQuery(userId));
        return Ok(result);
    }

    [HttpGet("user/{userId:guid}/unread-count")]
    public async Task<IActionResult> GetUnreadCount(Guid userId)
    {
        var result = await mediator.Send(new GetUnreadCountQuery(userId));
        return Ok(result);
    }

    [HttpPut("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id)
    {
        var result = await mediator.Send(new MarkNotificationReadCommand(id));
        return Ok(result);
    }

    [HttpPut("user/{userId:guid}/read-all")]
    public async Task<IActionResult> MarkAllRead(Guid userId)
    {
        var count = await mediator.Send(new MarkAllReadCommand(userId));
        return Ok(new { markedCount = count });
    }

    [HttpGet("emails/user/{userId:guid}")]
    public async Task<IActionResult> GetEmailLogs(Guid userId)
    {
        var result = await mediator.Send(new GetEmailLogsByUserIdQuery(userId));
        return Ok(result);
    }
}

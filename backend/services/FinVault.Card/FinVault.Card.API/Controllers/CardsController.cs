using FinVault.Card.Application.Commands.BlockCard;
using FinVault.Card.Application.Commands.IssueCard;
using FinVault.Card.Application.Commands.UnblockCard;
using FinVault.Card.Application.Commands.UpdateSpendingLimit;
using FinVault.Card.Application.Queries.GetAllCards;
using FinVault.Card.Application.Queries.GetCardById;
using FinVault.Card.Application.Queries.GetCardsByAccountId;
using FinVault.Card.Application.Queries.GetCardsByUserId;
using FinVault.Card.Application.Queries.GetCardTransactions;
using FinVault.Card.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinVault.Card.API.Controllers;

[ApiController]
[Route("api/cards")]
[Authorize]
public class CardsController(IMediator mediator) : ControllerBase
{
    [HttpPost("issue")]
    public async Task<IActionResult> Issue(IssueCardCommand command)
    {
        var result = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await mediator.Send(new GetCardByIdQuery(id));
        return Ok(result);
    }

    [HttpGet("account/{accountId:guid}")]
    public async Task<IActionResult> GetByAccountId(Guid accountId)
    {
        var result = await mediator.Send(new GetCardsByAccountIdQuery(accountId));
        return Ok(result);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId)
    {
        var result = await mediator.Send(new GetCardsByUserIdQuery(userId));
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,BankManager")]
    public async Task<IActionResult> GetAll([FromQuery] CardStatus? status)
    {
        var result = await mediator.Send(new GetAllCardsQuery(status));
        return Ok(result);
    }

    [HttpPost("{id:guid}/block")]
    public async Task<IActionResult> Block(Guid id)
    {
        var result = await mediator.Send(new BlockCardCommand(id));
        return Ok(result);
    }

    [HttpPost("{id:guid}/unblock")]
    public async Task<IActionResult> Unblock(Guid id)
    {
        var result = await mediator.Send(new UnblockCardCommand(id));
        return Ok(result);
    }

    [HttpPut("{id:guid}/limit")]
    public async Task<IActionResult> UpdateLimit(Guid id, UpdateSpendingLimitCommand command)
    {
        if (id != command.CardId)
            return BadRequest(new { error = "Route id does not match command CardId." });

        var result = await mediator.Send(command);
        return Ok(result);
    }

    [HttpGet("{id:guid}/transactions")]
    public async Task<IActionResult> GetTransactions(Guid id)
    {
        var result = await mediator.Send(new GetCardTransactionsQuery(id));
        return Ok(result);
    }
}

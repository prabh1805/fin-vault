using FinVault.Transaction.Application.Commands.CreateTransaction;
using FinVault.Transaction.Application.Commands.ReverseTransaction;
using FinVault.Transaction.Application.Queries.GetAccountBalance;
using FinVault.Transaction.Application.Queries.GetTransactionById;
using FinVault.Transaction.Application.Queries.GetTransactionsByAccountId;
using FinVault.Transaction.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinVault.Transaction.API.Controllers;

[ApiController]
[Route("api/transactions")]
[Authorize]
public class TransactionsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateTransactionCommand command)
    {
        var result = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await mediator.Send(new GetTransactionByIdQuery(id));
        return Ok(result);
    }

    [HttpGet("account/{accountId:guid}")]
    public async Task<IActionResult> GetByAccountId(
        Guid accountId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null,
        [FromQuery] TransactionType? type = null,
        [FromQuery] TransactionStatus? status = null)
    {
        var result = await mediator.Send(new GetTransactionsByAccountIdQuery(
            accountId, page, pageSize, dateFrom, dateTo, type, status));
        return Ok(result);
    }

    [HttpGet("account/{accountId:guid}/balance")]
    public async Task<IActionResult> GetBalance(Guid accountId)
    {
        var result = await mediator.Send(new GetAccountBalanceQuery(accountId));
        return Ok(new { accountId, balance = result });
    }

    [HttpPost("{id:guid}/reverse")]
    public async Task<IActionResult> Reverse(Guid id)
    {
        var result = await mediator.Send(new ReverseTransactionCommand(id));
        return Ok(result);
    }
}

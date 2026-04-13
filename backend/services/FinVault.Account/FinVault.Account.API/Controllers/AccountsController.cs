using FinVault.Account.Application.Commands.CreateAccount;
using FinVault.Account.Application.Commands.UpdateAccountStatus;
using FinVault.Account.Application.Queries.GetAccountById;
using FinVault.Account.Application.Queries.GetAccountByNumber;
using FinVault.Account.Application.Queries.GetAccountsByUserId;
using FinVault.Account.Application.Queries.GetAllAccounts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinVault.Account.API.Controllers;

[ApiController]
[Route("api/accounts")]
[Authorize]
public class AccountsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateAccountCommand command)
    {
        var result = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await mediator.Send(new GetAccountByIdQuery(id));
        return Ok(result);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId)
    {
        var result = await mediator.Send(new GetAccountsByUserIdQuery(userId));
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,BankManager")]
    public async Task<IActionResult> GetAll()
    {
        var result = await mediator.Send(new GetAllAccountsQuery());
        return Ok(result);
    }

    [HttpGet("number/{accountNumber}")]
    public async Task<IActionResult> GetByNumber(string accountNumber)
    {
        var result = await mediator.Send(new GetAccountByNumberQuery(accountNumber));
        return Ok(result);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateAccountStatusCommand command)
    {
        if (id != command.AccountId)
            return BadRequest(new { error = "Route id does not match command AccountId." });

        var result = await mediator.Send(command);
        return Ok(result);
    }
}

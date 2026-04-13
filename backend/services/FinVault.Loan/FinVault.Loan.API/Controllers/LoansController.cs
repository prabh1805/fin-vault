using FinVault.Loan.Application.Commands.ApplyForLoan;
using FinVault.Loan.Application.Commands.DisburseLoan;
using FinVault.Loan.Application.Commands.ReviewLoan;
using FinVault.Loan.Application.Queries.GetAllLoans;
using FinVault.Loan.Application.Queries.GetLoanById;
using FinVault.Loan.Application.Queries.GetLoanSchedule;
using FinVault.Loan.Application.Queries.GetLoansByUserId;
using FinVault.Loan.Application.Queries.GetPendingLoans;
using FinVault.Loan.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinVault.Loan.API.Controllers;

[ApiController]
[Route("api/loans")]
[Authorize]
public class LoansController(IMediator mediator) : ControllerBase
{
    [HttpPost("apply")]
    public async Task<IActionResult> Apply(ApplyForLoanCommand command)
    {
        var result = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await mediator.Send(new GetLoanByIdQuery(id));
        return Ok(result);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId)
    {
        var result = await mediator.Send(new GetLoansByUserIdQuery(userId));
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] LoanStatus? status)
    {
        var result = await mediator.Send(new GetAllLoansQuery(status));
        return Ok(result);
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        var result = await mediator.Send(new GetPendingLoansQuery());
        return Ok(result);
    }

    [HttpGet("{id:guid}/schedule")]
    public async Task<IActionResult> GetSchedule(Guid id)
    {
        var result = await mediator.Send(new GetLoanScheduleQuery(id));
        return Ok(result);
    }

    [HttpPut("{id:guid}/review")]
    public async Task<IActionResult> Review(Guid id, ReviewLoanCommand command)
    {
        var cmd = command with { LoanApplicationId = id };
        var result = await mediator.Send(cmd);
        return Ok(result);
    }

    [HttpPost("{id:guid}/disburse")]
    public async Task<IActionResult> Disburse(Guid id)
    {
        var result = await mediator.Send(new DisburseLoanCommand(id));
        return Ok(result);
    }
}

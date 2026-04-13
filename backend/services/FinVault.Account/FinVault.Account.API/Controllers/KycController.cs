using FinVault.Account.Application.Commands.SubmitKycDocument;
using FinVault.Account.Application.Commands.UpdateKycStatus;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinVault.Account.API.Controllers;

[ApiController]
[Route("api/accounts/kyc")]
[Authorize]
public class KycController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Submit(SubmitKycDocumentCommand command)
    {
        var result = await mediator.Send(command);
        return CreatedAtAction(null, new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = "Admin,BankManager")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateKycStatusCommand command)
    {
        if (id != command.DocumentId)
            return BadRequest(new { error = "Route id does not match command DocumentId." });

        var result = await mediator.Send(command);
        return Ok(result);
    }
}

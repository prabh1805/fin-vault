using FinVault.Loan.Application.Commands.RecordEmiPayment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinVault.Loan.API.Controllers;

[ApiController]
[Route("api/loans/emi")]
[Authorize]
public class EmiController(IMediator mediator) : ControllerBase
{
    [HttpPost("pay")]
    public async Task<IActionResult> Pay(RecordEmiPaymentCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }
}

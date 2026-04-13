using FinVault.Report.Application.Queries.GetAccountSummary;
using FinVault.Report.Application.Queries.GetLoanPortfolio;
using FinVault.Report.Application.Queries.GetTransactionReport;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinVault.Report.API.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin,BankManager")]
public class ReportsController(IMediator mediator) : ControllerBase
{
    [HttpGet("accounts")]
    public async Task<IActionResult> GetAccountSummary()
    {
        var result = await mediator.Send(new GetAccountSummaryQuery());
        return Ok(result);
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactionReport([FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo)
    {
        var result = await mediator.Send(new GetTransactionReportQuery(dateFrom, dateTo));
        return Ok(result);
    }

    [HttpGet("loans")]
    public async Task<IActionResult> GetLoanPortfolio()
    {
        var result = await mediator.Send(new GetLoanPortfolioQuery());
        return Ok(result);
    }
}

using FinVault.Report.Application.DTOs;
using MediatR;

namespace FinVault.Report.Application.Queries.GetAccountSummary;

public record GetAccountSummaryQuery : IRequest<AccountSummaryDto>;

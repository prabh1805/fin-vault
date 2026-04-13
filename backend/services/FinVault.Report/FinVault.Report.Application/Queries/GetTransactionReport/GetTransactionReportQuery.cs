using FinVault.Report.Application.DTOs;
using MediatR;

namespace FinVault.Report.Application.Queries.GetTransactionReport;

public record GetTransactionReportQuery(DateTime? DateFrom, DateTime? DateTo) : IRequest<TransactionReportDto>;

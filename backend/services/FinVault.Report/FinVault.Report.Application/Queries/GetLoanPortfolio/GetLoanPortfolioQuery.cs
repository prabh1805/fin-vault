using FinVault.Report.Application.DTOs;
using MediatR;

namespace FinVault.Report.Application.Queries.GetLoanPortfolio;

public record GetLoanPortfolioQuery : IRequest<LoanPortfolioDto>;

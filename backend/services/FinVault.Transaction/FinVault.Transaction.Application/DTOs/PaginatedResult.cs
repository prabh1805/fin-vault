namespace FinVault.Transaction.Application.DTOs;

public record PaginatedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize);

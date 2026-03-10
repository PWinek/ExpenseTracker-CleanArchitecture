using System.Collections.Generic;

namespace ExpenseTracker.Application.Queries.GetStatistics;

public record CategoryStatistic(string Category, decimal TotalAmount, int Count);

public record ExpenseStatisticsDto(
    int TotalExpensesCount,
    decimal TotalExpensesAmount,
    IReadOnlyList<CategoryStatistic> CategoryBreakdown
);

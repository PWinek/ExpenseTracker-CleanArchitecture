using MediatR;

namespace ExpenseTracker.Application.Queries.GetStatistics;

public record GetStatisticsQuery : IRequest<ExpenseStatisticsDto>;

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ExpenseTracker.Core.Interfaces;

namespace ExpenseTracker.Application.Queries.GetStatistics;

public class GetStatisticsQueryHandler : IRequestHandler<GetStatisticsQuery, ExpenseStatisticsDto>
{
    private readonly IExpenseRepository _expenseRepository;

    public GetStatisticsQueryHandler(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async Task<ExpenseStatisticsDto> Handle(GetStatisticsQuery request, CancellationToken cancellationToken)
    {
        var expenses = await _expenseRepository.GetAllAsync(cancellationToken);

        // This could be optimized at the DB level via custom queries, 
        // but for In-Memory/demonstration purposes, simple LINQ works.
        var totalAmount = expenses.Sum(e => e.Amount);
        var totalCount = expenses.Count();

        var breakdown = expenses
            .GroupBy(e => e.Category)
            .Select(g => new CategoryStatistic(g.Key, g.Sum(e => e.Amount), g.Count()))
            .OrderByDescending(x => x.TotalAmount)
            .ToList();

        return new ExpenseStatisticsDto(totalCount, totalAmount, breakdown);
    }
}

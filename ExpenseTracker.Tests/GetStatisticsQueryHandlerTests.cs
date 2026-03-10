using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using FluentAssertions;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Application.Queries.GetStatistics;

namespace ExpenseTracker.Tests;

public class GetStatisticsQueryHandlerTests
{
    private readonly Mock<IExpenseRepository> _mockRepo;
    private readonly GetStatisticsQueryHandler _handler;

    public GetStatisticsQueryHandlerTests()
    {
        _mockRepo = new Mock<IExpenseRepository>();
        _handler = new GetStatisticsQueryHandler(_mockRepo.Object);
    }

    [Fact]
    public async Task Handle_WithExpenses_ReturnsCorrectStatistics()
    {
        // Arrange
        var expenses = new List<Expense>
        {
            new Expense(100, "USD", DateTime.UtcNow, "Food", "Lunch"),
            new Expense(50, "USD", DateTime.UtcNow, "Food", "Dinner"),
            new Expense(200, "USD", DateTime.UtcNow, "Transport", "Gas")
        };

        _mockRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expenses);

        var query = new GetStatisticsQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.TotalExpensesCount.Should().Be(3);
        result.TotalExpensesAmount.Should().Be(350);
        result.CategoryBreakdown.Should().HaveCount(2);
        
        // Transport has 200, Food has 150 - sorted descending
        result.CategoryBreakdown[0].Category.Should().Be("Transport");
        result.CategoryBreakdown[0].TotalAmount.Should().Be(200);

        result.CategoryBreakdown[1].Category.Should().Be("Food");
        result.CategoryBreakdown[1].TotalAmount.Should().Be(150);
    }
}

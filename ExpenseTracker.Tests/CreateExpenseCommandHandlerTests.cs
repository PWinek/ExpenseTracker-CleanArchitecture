using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using FluentAssertions;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Application.Commands.CreateExpense;

namespace ExpenseTracker.Tests;

public class CreateExpenseCommandHandlerTests
{
    private readonly Mock<IExpenseRepository> _mockRepo;
    private readonly CreateExpenseCommandHandler _handler;

    public CreateExpenseCommandHandlerTests()
    {
        _mockRepo = new Mock<IExpenseRepository>();
        _handler = new CreateExpenseCommandHandler(_mockRepo.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldAddExpenseAndReturnDto()
    {
        // Arrange
        var command = new CreateExpenseCommand(
            150.50m, 
            "USD", 
            DateTime.UtcNow, 
            "Groceries", 
            "Weekly shopping"
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Amount.Should().Be(command.Amount);
        result.Category.Should().Be(command.Category);

        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}

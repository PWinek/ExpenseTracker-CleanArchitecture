using System;
using MediatR;
using ExpenseTracker.Application.DTOs;

namespace ExpenseTracker.Application.Commands.CreateExpense;

public record CreateExpenseCommand(
    decimal Amount,
    string Currency,
    DateTime Date,
    string Category,
    string Description
) : IRequest<ExpenseDto>;

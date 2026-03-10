using System;

namespace ExpenseTracker.Application.DTOs;

public record ExpenseDto(
    Guid Id,
    decimal Amount,
    string Currency,
    DateTime Date,
    string Category,
    string Description
);

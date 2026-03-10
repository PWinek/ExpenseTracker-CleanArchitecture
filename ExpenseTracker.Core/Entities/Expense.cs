using System;

namespace ExpenseTracker.Core.Entities;

public class Expense
{
    public Guid Id { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public DateTime Date { get; private set; }
    public string Category { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    // EF Core constructor
    private Expense() { }

    public Expense(decimal amount, string currency, DateTime date, string category, string description)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.", nameof(amount));

        Id = Guid.NewGuid();
        Amount = amount;
        Currency = currency ?? "PLN";
        Date = date;
        Category = category;
        Description = description;
    }

    public void Update(decimal amount, string currency, DateTime date, string category, string description)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.", nameof(amount));

        Amount = amount;
        Currency = currency;
        Date = date;
        Category = category;
        Description = description;
    }
}

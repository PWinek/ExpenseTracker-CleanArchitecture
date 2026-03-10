using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Infrastructure.Services;

public class CsvExpenseRecord
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class CsvExpenseParser : ICsvExpenseParser
{
    public async Task<IEnumerable<Expense>> ParseAsync(Stream csvStream, CancellationToken cancellationToken = default)
    {
        var expenses = new List<Expense>();
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Delimiter = ","
        };

        using var reader = new StreamReader(csvStream);
        using var csv = new CsvReader(reader, config);

        await foreach (var record in csv.GetRecordsAsync<CsvExpenseRecord>(cancellationToken))
        {
            try
            {
                var expense = new Expense(
                    record.Amount,
                    record.Currency,
                    record.Date,
                    record.Category,
                    record.Description
                );
                expenses.Add(expense);
            }
            catch (Exception)
            {
                // In production, we might want to log the error and continue, 
                // or throw aggregate exception. For simplicity, we just skip invalid rows.
            }
        }

        return expenses;
    }
}

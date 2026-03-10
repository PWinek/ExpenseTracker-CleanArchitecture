using System.IO;
using MediatR;

namespace ExpenseTracker.Application.Commands.ImportExpensesFromCsv;

public record ImportExpensesFromCsvCommand(Stream CsvStream) : IRequest<int>;

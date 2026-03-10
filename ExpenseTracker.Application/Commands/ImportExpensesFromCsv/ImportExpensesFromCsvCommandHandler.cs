using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Application.Interfaces;
using System.Linq;

namespace ExpenseTracker.Application.Commands.ImportExpensesFromCsv;

public class ImportExpensesFromCsvCommandHandler : IRequestHandler<ImportExpensesFromCsvCommand, int>
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly ICsvExpenseParser _csvParser;

    public ImportExpensesFromCsvCommandHandler(IExpenseRepository expenseRepository, ICsvExpenseParser csvParser)
    {
        _expenseRepository = expenseRepository;
        _csvParser = csvParser;
    }

    public async Task<int> Handle(ImportExpensesFromCsvCommand request, CancellationToken cancellationToken)
    {
        var expenses = await _csvParser.ParseAsync(request.CsvStream, cancellationToken);
        
        var expensesList = expenses.ToList();

        if (expensesList.Any())
        {
            await _expenseRepository.AddRangeAsync(expensesList, cancellationToken);
        }

        return expensesList.Count;
    }
}

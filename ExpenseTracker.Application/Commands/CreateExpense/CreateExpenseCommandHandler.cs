using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Application.DTOs;

namespace ExpenseTracker.Application.Commands.CreateExpense;

public class CreateExpenseCommandHandler : IRequestHandler<CreateExpenseCommand, ExpenseDto>
{
    private readonly IExpenseRepository _expenseRepository;

    public CreateExpenseCommandHandler(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async Task<ExpenseDto> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = new Expense(
            request.Amount,
            request.Currency,
            request.Date,
            request.Category,
            request.Description
        );

        await _expenseRepository.AddAsync(expense, cancellationToken);
        
        return new ExpenseDto(
            expense.Id,
            expense.Amount,
            expense.Currency,
            expense.Date,
            expense.Category,
            expense.Description
        );
    }
}

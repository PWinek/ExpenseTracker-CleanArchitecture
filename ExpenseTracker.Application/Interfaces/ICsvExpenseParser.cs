using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Application.Interfaces;

public interface ICsvExpenseParser
{
    Task<IEnumerable<Expense>> ParseAsync(Stream csvStream, CancellationToken cancellationToken = default);
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Infrastructure.Data;
using ExpenseTracker.Infrastructure.Data.Repositories;
using ExpenseTracker.Infrastructure.Services;

namespace ExpenseTracker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Using InMemory Database for simplicity and quick start.
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase("ExpenseTrackerDb"));

        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        services.AddScoped<ICsvExpenseParser, CsvExpenseParser>();

        return services;
    }
}

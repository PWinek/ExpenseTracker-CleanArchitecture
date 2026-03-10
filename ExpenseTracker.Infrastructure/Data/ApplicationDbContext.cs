using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Expense> Expenses => Set<Expense>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Expense>(builder =>
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Amount).IsRequired();
            builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
            builder.Property(e => e.Category).HasMaxLength(100).IsRequired();
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.Date).IsRequired();
        });
    }
}

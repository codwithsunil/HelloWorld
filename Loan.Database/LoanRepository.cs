using _1stApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanTraining.Database;

public class LoanRepository
{
    private readonly LoanDbContextFactory factory = new();

    public void ApplyMigrations()
    {
        using var db = factory.CreateDbContext([]);
        db.Database.Migrate();
    }

    public List<Customer> GetCustomersWithLoans()
    {
        using var db = factory.CreateDbContext([]);
        // Load loans before the context is disposed. This is a read-only report.
        return db.Customers.AsNoTracking()
            .Include(customer => customer.Loans)
            .OrderBy(customer => customer.Id)
            .ToList();
    }
}

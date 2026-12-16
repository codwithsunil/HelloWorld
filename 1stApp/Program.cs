using LoanManagemet.Services;
using Microsoft.EntityFrameworkCore;

// After changing the model, create a migration in Package Manager Console:
// Add-Migration MigrationName -Context LoanTrainingDB

using var db = new LoanDbContextFactory().CreateDbContext(args);

// Migrate connects to SQL Server, creates the database if needed,
// and applies only migrations that have not already been applied.
Console.WriteLine("Checking LoanTrainingEFCoreDB for pending migrations...");
db.Database.Migrate();
Console.WriteLine("Connected to LoanTrainingEFCoreDB. The database is up to date.");


LoanManager loanManager= new LoanManager();

var loans = loanManager.GetCustomersWithLoans();

foreach (var item in loans)
{
    Console.WriteLine(item.CustomerName);
}

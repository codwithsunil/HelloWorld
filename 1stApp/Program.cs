using LoanTraining.Business;
using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var india = CultureInfo.GetCultureInfo("en-IN");
var service = new LoanService();

Console.WriteLine("Checking LoanTrainingEFCoreDB for pending migrations...");
service.Initialize();
Console.WriteLine("Database is up to date.");

// The UI formats results. It does not query SQL Server or calculate totals.
var summaries = service.GetCustomerSummaries();
Console.WriteLine("\nCustomer | Loans | Total principal");
foreach (var summary in summaries)
{
    Console.WriteLine($"{summary.Name} | {summary.LoanCount} | {summary.TotalPrincipal.ToString("C2", india)}");
}

if (summaries.Count == 0)
    Console.WriteLine("No customers in the database yet.");

// Show the same calculation even when the training database is empty.
var example = service.CalculateSummary("Rahul", [12000m, 6000m]);
Console.WriteLine("\nClassroom example (not saved)");
Console.WriteLine($"{example.Name} has {example.LoanCount} loans totalling {example.TotalPrincipal.ToString("C2", india)}.");
//Add-Migration InitialThreeLayer -Project Loan.Database -StartupProject 1stApp -Context LoanTrainingDB
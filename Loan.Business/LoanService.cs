using LoanTraining.Database;

namespace LoanTraining.Business;

// Only the information the UI needs crosses the business layer.
public record LoanSummary(string Name, int LoanCount, decimal TotalPrincipal);

public class LoanService
{
    private readonly LoanRepository repository = new();

    public void Initialize()
    {
        repository.ApplyMigrations();
    }

    public List<LoanSummary> GetCustomerSummaries()
    {
        var summaries = new List<LoanSummary>();
        foreach (var customer in repository.GetCustomersWithLoans())
        {
            var amounts = customer.Loans.Select(loan => loan.PrincipalAmount).ToList();
            summaries.Add(CalculateSummary(customer.CustomerName, amounts));
        }
        return summaries;
    }

    public LoanSummary CalculateSummary(string name, IReadOnlyList<decimal> amounts)
    {
        // Total principal is the sum originally borrowed, before interest or repayments.
        return new LoanSummary(name, amounts.Count, amounts.Sum());
    }
}

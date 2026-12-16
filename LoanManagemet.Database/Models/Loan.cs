namespace LoanManagemet.Database.Models;

public class Loan
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public decimal PrincipalAmount { get; set; }
    public DateTime LoanDate { get; set; }

    // EF fills this navigation when the related customer is loaded.
    public Customer Customer { get; set; } = null!;
}

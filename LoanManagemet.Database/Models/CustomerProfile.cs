namespace LoanManagemet.Database.Models;

public class CustomerProfile
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Address { get; set; }
    public Customer Customer { get; set; } = null!;
}

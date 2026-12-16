using System.ComponentModel.DataAnnotations;

namespace _1stApp.Models;

// Each entity represents one row in a table.
public class Customer
{    // EF Core recognizes a property named Id as the primary key by convention.
    public int Id { get; set; }
    public required string CustomerName { get; set; }
    public required string City { get; set; }
    public required string Pin { get; set; }

    public List<Loan> Loans { get; } = new();
    public CustomerProfile? Profile { get; set; }
}

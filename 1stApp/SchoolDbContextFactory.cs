using _1stApp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class SchoolDbContextFactory
    : IDesignTimeDbContextFactory<LoanTrainingDB>
{
    private const string ConnectionString =
       @"Server=(localdb)\MSSQLLocalDB;Database=LoanTrainingDB1;Trusted_Connection=True;TrustServerCertificate=True;";

    public LoanTrainingDB CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<LoanTrainingDB>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new LoanTrainingDB(options);
    }
}
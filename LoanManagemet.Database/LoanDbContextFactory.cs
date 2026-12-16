using LoanManagemet.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class LoanDbContextFactory
    : IDesignTimeDbContextFactory<LoanTrainingDB>
{
    private const string ConnectionString =
       @"Server=(localdb)\MSSQLLocalDB;Database=LoanTrainingEFCoreDB1;Trusted_Connection=True;TrustServerCertificate=True;";

    public LoanTrainingDB CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<LoanTrainingDB>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new LoanTrainingDB(options);
    }
}

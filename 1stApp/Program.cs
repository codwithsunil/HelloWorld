using _1stApp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using static System.Net.Mime.MediaTypeNames;


try
{
    using var db1 = new SchoolDbContextFactory()
        .CreateDbContext(Array.Empty<string>());

    db1.Database.Migrate();
}
catch (Exception ex)
{
   // MessageBox.Show(ex.Message, "Database setup failed");
    //return;
}




const string connectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=LoanTrainingDB;Trusted_Connection=True;TrustServerCertificate=True;";

var options = new DbContextOptionsBuilder<LoanTrainingDB>()
    .UseSqlServer(connectionString)
    .Options;

using var db = new LoanTrainingDB(options);

// 
//db.MyProperty = 12;

var students = db.Customers
    .OrderBy(student => student.Id)
    .ToList(); // linq select * from Customers 

foreach (var student in students)
{
    Console.WriteLine($"{student.Id} - {student.CustomerName}");
}

Console.ReadKey();


//| Step | What it does |
//|---|---|
//| `Add-Migration InitialCreate` | Generates C# migration files from the EF Core model. You run this in Visual Studio. |
//| `db.Database.Migrate()` | Applies pending migrations to SQL Server. The app runs this at startup. |
using _1stApp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;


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
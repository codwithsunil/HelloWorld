using _1stApp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;


const string connectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=LoanTrainingDB;Trusted_Connection=True;TrustServerCertificate=True;";

var options = new DbContextOptionsBuilder<LoanTrainingDB>()
    .UseSqlServer(connectionString)
    .Options;

using var db = new LoanTrainingDB(options);


// Getall 

var students = db.Customers
    .OrderBy(student => student.Id)
    .ToList(); // linq select * from Customers 

//To add the new recors in database 

Customers customer = new Customers();

Customers customers= new Customers
{
    Id = 6,
    CustomerName = "John Doe",
    City = "New York"
};

db.Add(customers);

db.SaveChanges(); // save the changes to the database

//update 
customer = db.Customers.Where(x => x.CustomerName == "Neha").FirstOrDefault(); // find the record with Id 6
customer.CustomerName = "Priya Sharma"; // update the customer name
db.SaveChanges(); // save the changes to the database
// Remove the record with Id 6
var customerDb = db.Customers.Where(x => x.Id == 6).FirstOrDefault(); // find the record with Id 6
db.Remove(customer); // delete the record)
db.SaveChanges(); // save the changes to the database
Console.WriteLine("Record deleted successfully.");

//db.MyProperty = 12;


Console.ReadKey();
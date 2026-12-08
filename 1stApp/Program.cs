using _1stApp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;


const string connectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=LoanTrainingDB;Trusted_Connection=True;TrustServerCertificate=True;";

var options = new DbContextOptionsBuilder<LoanTrainingDB>()
    .UseSqlServer(connectionString)
    .Options;

using var db = new LoanTrainingDB(options);

var customers = CustomerManager.GetAll(db);

foreach (var cust in customers)
{
    Console.WriteLine(cust.CustomerName);

}

// Ebter the choice 1 ,2 ,3 


//Add 
//enter first 
//Updatye 
//end Name or Id 
//Deletye 


//Enter 
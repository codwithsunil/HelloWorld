using _1stApp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;


const string connectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=LoanTrainingDB;Trusted_Connection=True;TrustServerCertificate=True;";

var options = new DbContextOptionsBuilder<LoanTrainingDB>()
    .UseSqlServer(connectionString)
    .Options;

using var db = new LoanTrainingDB(options);

// get the id
Console.WriteLine("Enter Id");
int Id = Convert.ToInt32(Console.ReadLine()); // view -> console app 

//get the name 
Console.WriteLine("Enter Name ");
string name = Console.ReadLine(); // view -> console app 


// Enter City 
Console.WriteLine("Enter City");
string city = Console.ReadLine(); // view -> console app 

// Fill The View Model 
CustomerViewModel customerViewModel = new CustomerViewModel
{
    Id = Id,
    City = city,
    CustomerName = name
};

// Ebter the choice 1 ,2 ,3 
var item = CustomerManager.Update(db, customerViewModel);

Console.WriteLine("New Id =" + item.Id);

//Add 
//enter first 
//Updatye 
//end Name or Id 
//Deletye 


//Enter 
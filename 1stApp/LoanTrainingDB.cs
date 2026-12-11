using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace _1stApp
{
    // dataabse 
    public class LoanTrainingDB : DbContext
    {
        //public int MyProperty { get; set; }


        // constructor 
        // option some sort of setting that will help LoanTrainingDB to comnunicate with Database 
        public LoanTrainingDB(DbContextOptions<LoanTrainingDB> options)
       : base(options)
        {
        }

        // table  databse -- connected 
        public DbSet<Customers> Customers => Set<Customers>();

    }
}

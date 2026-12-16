using LoanManagemet.Database.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LoanManagemet.Services
{
    public class LoanManager
    {

        private readonly LoanDbContextFactory factory = new();

        public void ApplyMigrations()
        {
            using var db = factory.CreateDbContext([]);
            db.Database.Migrate();
        }

        public List<Customer> GetCustomersWithLoans()
        {
            using var db = factory.CreateDbContext([]);
            // Load loans before the context is disposed. This is a read-only report.
            return db.Customers.AsNoTracking()
                .Include(customer => customer.Loans)
                .OrderBy(customer => customer.Id)
                .ToList();
        }

    }
}

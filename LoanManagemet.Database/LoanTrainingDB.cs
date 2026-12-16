using LoanManagemet.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagemet.Database
{
    public class LoanTrainingDB : DbContext
    {
       


        public LoanTrainingDB(DbContextOptions<LoanTrainingDB> options) : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Loan> Loans => Set<Loan>();
        public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    // SQL Server generates each IDENTITY value on insert, starting at 1.
        //    modelBuilder.Entity<Customer>().Property(c => c.Id).UseIdentityColumn();
        //    modelBuilder.Entity<Loan>().Property(l => l.Id).UseIdentityColumn();
        //    modelBuilder.Entity<CustomerProfile>().Property(p => p.Id).UseIdentityColumn();

        //    modelBuilder.Entity<Customer>().Property(c => c.CustomerName).IsRequired();
        //    modelBuilder.Entity<Loan>().Property(l => l.PrincipalAmount).HasPrecision(18, 2);

        //    // Many loans can share the same foreign key pointing to Customers.Id.
        //    modelBuilder.Entity<Loan>()
        //        .HasOne(l => l.Customer)
        //        .WithMany(c => c.Loans)
        //        .HasForeignKey(l => l.CustomerId);

        //    // WithOne creates a unique index on CustomerId. A customer can have
        //    // zero profiles, but two profiles cannot point to the same customer.
        //    modelBuilder.Entity<CustomerProfile>()
        //        .HasOne(p => p.Customer)
        //        .WithOne(c => c.Profile)
        //        .HasForeignKey<CustomerProfile>(p => p.CustomerId);
        //}



    }
}

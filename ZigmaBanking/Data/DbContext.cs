using Microsoft.EntityFrameworkCore;

using ZigmaBanking.Models;

namespace ZigmaBanking.Data

{

    public class ZigmaDbContext : DbContext

    {

        public ZigmaDbContext(DbContextOptions<ZigmaDbContext> options)

            : base(options)

        {
            //var optionsBuilder = new DbContextOptionsBuilder<ZigmaDbContext>();
            // 👇 Replace this with your SSMS connection string
            //optionsBuilder.UseSqlServer("Server=10.0.0.165;Database=ZigmaBankingDb;Trusted_Connection=True;TrustServerCertificate=True;");
            
        }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Account> Accounts { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {

            base.OnModelCreating(modelBuilder);

            // Configure decimal precision

            modelBuilder.Entity<Account>()

                .Property(a => a.Balance)

                .HasPrecision(18, 2);

            modelBuilder.Entity<Transaction>()

                .Property(t => t.Amount)

                .HasPrecision(18, 2);

        }

    }

}

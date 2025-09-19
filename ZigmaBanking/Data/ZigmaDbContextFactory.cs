using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace ZigmaBanking.Data
{
    public class ZigmaDbContextFactory : IDesignTimeDbContextFactory<ZigmaDbContext>
    {
        public ZigmaDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ZigmaDbContext>();
            // 👇 Replace this with your SSMS connection string
            optionsBuilder.UseSqlServer("Server=10.0.0.165;Database=ZigmaBankingDb;Trusted_Connection=True;TrustServerCertificate=True;");
            return new ZigmaDbContext(optionsBuilder.Options);
        }
    }
}
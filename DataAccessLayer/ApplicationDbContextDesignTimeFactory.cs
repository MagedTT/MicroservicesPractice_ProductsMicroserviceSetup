using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataAccessLayer;

public class ApplicationDbContextDesignTimeFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<ApplicationDbContext> builder = new();

        builder.UseSqlServer(Environment.GetEnvironmentVariable("ProductsMicroservice_ConnectionString"));

        return new ApplicationDbContext(builder.Options);
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CrazyZoo.EF;

public class ZooDbContextFactory
    : IDesignTimeDbContextFactory<ZooDbContext>
{
    public ZooDbContext CreateDbContext(
        string[] args)
    {
        var options =
            new DbContextOptionsBuilder<ZooDbContext>();

        options.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;
              Database=CrazyZooEfDb;
              Integrated Security=true;
              TrustServerCertificate=True;");

        return new ZooDbContext(
            options.Options);
    }
}
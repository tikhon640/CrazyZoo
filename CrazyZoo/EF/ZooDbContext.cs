using CrazyZoo.Core.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace CrazyZoo.EF;

public class ZooDbContext : DbContext
{
    public DbSet<AnimalDto> Animals { get; set; }

    public ZooDbContext(
        DbContextOptions<ZooDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnimalDto>()
            .HasKey(a => a.Id);

        base.OnModelCreating(modelBuilder);
    }
}
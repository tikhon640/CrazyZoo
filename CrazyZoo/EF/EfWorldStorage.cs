using CrazyZoo.Core.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CrazyZoo.EF;

public class EfWorldStorage
{
    private readonly ZooDbContext db;

    public EfWorldStorage(ZooDbContext db)
    {
        this.db = db;
    }

    public async Task SaveAsync(WorldDto world)
    {
        db.Animals.RemoveRange(db.Animals);

        await db.SaveChangesAsync();

        await db.Animals.AddRangeAsync(
            world.Animals);

        await db.SaveChangesAsync();
    }

    public async Task<WorldDto> LoadAsync()
    {
        var world = new WorldDto();

        world.Animals =
            await db.Animals.ToListAsync();

        return world;
    }
}
using System.IO;
using System.Text.Json;
using CrazyZoo.Core.DTOs;

namespace CrazyZoo.Storage;

public class JsonWorldStorage : IWorldStorage
{
    public async Task SaveAsync(
        WorldDto world,
        string path,
        CancellationToken token = default)
    {
        await using var stream =
            File.Create(path);

        await JsonSerializer.SerializeAsync(
            stream,
            world,
            cancellationToken: token);
    }

    public async Task<WorldDto> LoadAsync(
        string path,
        CancellationToken token = default)
    {
        await using var stream =
            File.OpenRead(path);

        return await JsonSerializer.DeserializeAsync<WorldDto>(
                   stream,
                   cancellationToken: token)
               ?? new WorldDto();
    }
}
using CrazyZoo.Core.DTOs;

namespace CrazyZoo.Storage;

public interface IWorldStorage
{
    Task SaveAsync(
        WorldDto world,
        string path,
        CancellationToken token = default);

    Task<WorldDto> LoadAsync(
        string path,
        CancellationToken token = default);
}
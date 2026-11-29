using System.IO;
using System.Xml.Serialization;
using CrazyZoo.Core.DTOs;

namespace CrazyZoo.Storage;

public class XmlWorldStorage : IWorldStorage
{
    public async Task SaveAsync(
        WorldDto world,
        string path,
        CancellationToken token = default)
    {
        await Task.Run(() =>
        {
            var serializer =
                new XmlSerializer(typeof(WorldDto));

            using var stream =
                File.Create(path);

            serializer.Serialize(stream, world);

        }, token);
    }

    public async Task<WorldDto> LoadAsync(
        string path,
        CancellationToken token = default)
    {
        return await Task.Run(() =>
        {
            var serializer =
                new XmlSerializer(typeof(WorldDto));

            using var stream =
                File.OpenRead(path);

            return (WorldDto)
                serializer.Deserialize(stream)!;

        }, token);
    }
}

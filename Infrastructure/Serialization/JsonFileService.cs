using System.IO;
using System.Text.Json;

namespace TaskTracker.Infrastructure.Serialization;

public sealed class JsonFileService
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };

    public async Task<T?> ReadAsync<T>(string path)
    {
        if (!File.Exists(path))
            return default;

        var json = await File.ReadAllTextAsync(path);
        return JsonSerializer.Deserialize<T>(json, Options);
    }

    public async Task WriteAsync<T>(string path, T data)
    {
        var directory = Path.GetDirectoryName(path);
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory!);

        var json = JsonSerializer.Serialize(data, Options);
        await File.WriteAllTextAsync(path, json);
    }
}

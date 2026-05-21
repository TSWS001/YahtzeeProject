using System.Text.Json;

namespace YahtzeeProject.Infrastructure.Persistence.Json;

public class JsonFileStore : IFileStore
{
    private readonly string _basePath;

    public JsonFileStore()
    {
        _basePath = AppContext.BaseDirectory;
        Console.WriteLine($"BasePath: {_basePath}");
    }

    public async Task<List<T>> ReadAsync<T>(string fileName)
    {
        var path = Path.Combine(_basePath, fileName);

        if (!File.Exists(path))
            return new List<T>();

        var json = await File.ReadAllTextAsync(path);

        return JsonSerializer.Deserialize<List<T>>(json)
               ?? new List<T>();
    }

    public async Task WriteAsync<T>(string fileName, List<T> data)
    {
        var path = Path.Combine(_basePath, fileName);

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(path, json);
    }
}

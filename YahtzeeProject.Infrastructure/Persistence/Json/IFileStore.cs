namespace YahtzeeProject.Infrastructure.Persistence.Json;

public interface IFileStore
{
    Task<List<T>> ReadAsync<T>(string fileName);
    Task WriteAsync<T>(string fileName, List<T> data);
}

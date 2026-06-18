namespace UVS_WPF_Assignment.Repositories;

public interface IGeneratedDataRepository
{
    Task InitializeAsync();

    Task SaveAsync(int threadId, DateTime timestamp, string data, CancellationToken cancellationToken);
}
